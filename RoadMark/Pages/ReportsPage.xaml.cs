using RoadMark.Helpers;
using RoadMark.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using RoadMark.Export;

namespace RoadMark.Pages
{
    public partial class ReportsPage : Page
    {
        private List<WorkTask> _lastReportResult = new List<WorkTask>();
        public ReportsPage()
        {
            InitializeComponent();

            LoadFilters();
            SetDefaultDates();
        }

        private void LoadFilters()
        {
            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    var roadObjects = db.RoadObjects
                        .OrderBy(o => o.ObjectName)
                        .ToList();

                    roadObjects.Insert(0, new RoadObject
                    {
                        ID = 0,
                        ObjectName = "Все объекты"
                    });

                    RoadObjectComboBox.ItemsSource = roadObjects;
                    RoadObjectComboBox.SelectedValue = 0;

                    var statuses = db.WorkTaskStatuses
                        .OrderBy(s => s.ID)
                        .ToList();

                    statuses.Insert(0, new WorkTaskStatus
                    {
                        ID = 0,
                        StatusName = "Все статусы"
                    });

                    StatusComboBox.ItemsSource = statuses;
                    StatusComboBox.SelectedValue = 0;
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки фильтров отчёта:\n" + ex.Message);
            }
        }

        private void SetDefaultDates()
        {
            DateFromPicker.SelectedDate = DateTime.Now.Date.AddDays(-30);
            DateToPicker.SelectedDate = DateTime.Now.Date;
        }

        private void GenerateReportButton_Click(object sender, RoutedEventArgs e)
        {
            GenerateReport();
        }

        private void GenerateReport()
        {
            if (DateFromPicker.SelectedDate == null)
            {
                MessageHelper.ShowError("Выберите дату начала периода.");
                return;
            }

            if (DateToPicker.SelectedDate == null)
            {
                MessageHelper.ShowError("Выберите дату окончания периода.");
                return;
            }

            DateTime dateFrom = DateFromPicker.SelectedDate.Value.Date;
            DateTime dateTo = DateToPicker.SelectedDate.Value.Date;

            if (dateTo < dateFrom)
            {
                MessageHelper.ShowError("Дата окончания периода не может быть раньше даты начала.");
                return;
            }

            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    IQueryable<WorkTask> query = db.WorkTasks
                        .Include(t => t.RoadObject)
                        .Include(t => t.WorkTaskStatus)
                        .Include(t => t.WorkTaskSpecialists.Select(x => x.Specialist))
                        .Where(t => t.TaskDate >= dateFrom && t.TaskDate <= dateTo);

                    if (RoadObjectComboBox.SelectedValue != null)
                    {
                        int roadObjectId;

                        if (int.TryParse(RoadObjectComboBox.SelectedValue.ToString(), out roadObjectId))
                        {
                            if (roadObjectId != 0)
                            {
                                query = query.Where(t => t.RoadObjectID == roadObjectId);
                            }
                        }
                    }

                    if (StatusComboBox.SelectedValue != null)
                    {
                        int statusId;

                        if (int.TryParse(StatusComboBox.SelectedValue.ToString(), out statusId))
                        {
                            if (statusId != 0)
                            {
                                query = query.Where(t => t.StatusID == statusId);
                            }
                        }
                    }

                    List<WorkTask> result = query
                     .OrderBy(t => t.TaskDate)
                     .ThenBy(t => t.StartTime)
                     .ToList();

                    _lastReportResult = result;

                    ReportDataGrid.ItemsSource = result;

                    ReportSummaryTextBlock.Text =
                        "Найдено заданий: " + result.Count +
                        ". Период: " + dateFrom.ToString("dd.MM.yyyy") +
                        " — " + dateTo.ToString("dd.MM.yyyy") + ".";
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка формирования отчёта:\n" + ex.Message);
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            SetDefaultDates();

            RoadObjectComboBox.SelectedValue = 0;
            StatusComboBox.SelectedValue = 0;

            _lastReportResult = new List<WorkTask>();

            ReportDataGrid.ItemsSource = null;
            ReportSummaryTextBlock.Text = "Выберите параметры и нажмите «Сформировать»";
        }

        private void ExportPdfButton_Click(object sender, RoutedEventArgs e)
        {
            if (_lastReportResult == null || _lastReportResult.Count == 0)
            {
                MessageHelper.ShowError("Сначала сформируйте отчёт. Данных для экспорта нет.");
                return;
            }

            if (DateFromPicker.SelectedDate == null || DateToPicker.SelectedDate == null)
            {
                MessageHelper.ShowError("Выберите период отчёта.");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Title = "Сохранение отчёта в PDF",
                Filter = "PDF-файл (*.pdf)|*.pdf",
                FileName = "Отчет_по_заданиям_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".pdf"
            };

            bool? result = saveFileDialog.ShowDialog();

            if (result != true)
                return;

            try
            {
                string roadObjectName = "Все объекты";
                string statusName = "Все статусы";

                RoadObject selectedObject = RoadObjectComboBox.SelectedItem as RoadObject;
                if (selectedObject != null)
                {
                    roadObjectName = selectedObject.ObjectName;
                }

                WorkTaskStatus selectedStatus = StatusComboBox.SelectedItem as WorkTaskStatus;
                if (selectedStatus != null)
                {
                    statusName = selectedStatus.StatusName;
                }

                PdfReportExporter.ExportWorkTasksReport(
                    _lastReportResult,
                    saveFileDialog.FileName,
                    DateFromPicker.SelectedDate.Value.Date,
                    DateToPicker.SelectedDate.Value.Date,
                    roadObjectName,
                    statusName);

                bool openFile = MessageHelper.ShowConfirm(
                    "PDF-отчёт успешно сохранён.\n\nОткрыть файл для просмотра и печати?");

                if (openFile)
                {
                    PdfReportExporter.OpenPdf(saveFileDialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка экспорта отчёта в PDF:\n" + ex.Message);
            }
        }
    }
}

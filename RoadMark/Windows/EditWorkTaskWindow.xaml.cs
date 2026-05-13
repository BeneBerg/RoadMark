using RoadMark.Helpers;
using RoadMark.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace RoadMark.Windows
{
    public partial class EditWorkTaskWindow : Window
    {
        private readonly int _workTaskId;

        public bool IsSaved { get; private set; }

        public EditWorkTaskWindow(int workTaskId)
        {
            InitializeComponent();

            _workTaskId = workTaskId;

            LoadComboBoxes();
            LoadWorkTask();
        }

        private void LoadComboBoxes()
        {
            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    RoadObjectComboBox.ItemsSource = db.RoadObjects
                        .OrderBy(o => o.ObjectName)
                        .ToList();

                    StatusComboBox.ItemsSource = db.WorkTaskStatuses
                        .OrderBy(s => s.ID)
                        .ToList();

                    SpecialistsListBox.ItemsSource = db.Specialists
                        .Where(s => s.IsActive)
                        .OrderBy(s => s.Surname)
                        .ThenBy(s => s.FirstName)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки данных:\n" + ex.Message);
            }
        }

        private void LoadWorkTask()
        {
            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    var task = db.WorkTasks
                        .Include(t => t.WorkTaskSpecialists)
                        .FirstOrDefault(t => t.ID == _workTaskId);

                    if (task == null)
                    {
                        MessageHelper.ShowError("Задание не найдено.");
                        Close();
                        return;
                    }

                    RoadObjectComboBox.SelectedValue = task.RoadObjectID;
                    TaskDatePicker.SelectedDate = task.TaskDate;
                    StartTimeTextBox.Text = task.StartTime.ToString(@"hh\:mm");
                    EndTimeTextBox.Text = task.EndTime.ToString(@"hh\:mm");
                    StatusComboBox.SelectedValue = task.StatusID;
                    DescriptionTextBox.Text = task.Description;

                    List<int> selectedSpecialistIds = task.WorkTaskSpecialists
                        .Select(x => x.SpecialistID)
                        .ToList();

                    foreach (Specialist specialist in SpecialistsListBox.Items)
                    {
                        if (selectedSpecialistIds.Contains(specialist.ID))
                        {
                            SpecialistsListBox.SelectedItems.Add(specialist);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки задания:\n" + ex.Message);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string startTime = StartTimeTextBox.Text.Trim();
            string endTime = EndTimeTextBox.Text.Trim();
            string description = DescriptionTextBox.Text.Trim();

            List<string> errors = ValidationHelper.ValidateWorkTask(
                RoadObjectComboBox.SelectedItem,
                TaskDatePicker.SelectedDate,
                startTime,
                endTime,
                StatusComboBox.SelectedItem);

            if (SpecialistsListBox.SelectedItems.Count == 0)
            {
                errors.Add("Выберите хотя бы одного специалиста.");
            }

            if (errors.Any())
            {
                MessageHelper.ShowValidationErrors(errors);
                return;
            }

            try
            {
                TimeSpan start = TimeSpan.Parse(startTime);
                TimeSpan end = TimeSpan.Parse(endTime);

                using (var db = new RoadMarkingManagementEntities())
                {
                    var task = db.WorkTasks
                        .Include(t => t.WorkTaskSpecialists)
                        .FirstOrDefault(t => t.ID == _workTaskId);

                    if (task == null)
                    {
                        MessageHelper.ShowError("Задание не найдено.");
                        return;
                    }

                    task.RoadObjectID = (int)RoadObjectComboBox.SelectedValue;
                    task.TaskDate = TaskDatePicker.SelectedDate.Value.Date;
                    task.StartTime = start;
                    task.EndTime = end;
                    task.StatusID = (int)StatusComboBox.SelectedValue;
                    task.Description = string.IsNullOrWhiteSpace(description) ? null : description;

                    db.WorkTaskSpecialists.RemoveRange(task.WorkTaskSpecialists);

                    foreach (Specialist selectedSpecialist in SpecialistsListBox.SelectedItems)
                    {
                        db.WorkTaskSpecialists.Add(new WorkTaskSpecialist
                        {
                            WorkTaskID = task.ID,
                            SpecialistID = selectedSpecialist.ID,
                            Comment = null
                        });
                    }

                    db.SaveChanges();
                }

                IsSaved = true;

                MessageHelper.ShowInfo("Задание успешно обновлено.");

                Close();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка сохранения задания:\n" + ex.Message);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}

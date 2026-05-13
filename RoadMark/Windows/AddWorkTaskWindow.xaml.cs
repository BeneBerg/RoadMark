using RoadMark.Helpers;
using RoadMark.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace RoadMark.Windows
{
    public partial class AddWorkTaskWindow : Window
    {
        public bool IsSaved { get; private set; }

        public AddWorkTaskWindow()
        {
            InitializeComponent();
            LoadComboBoxes();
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

                    TaskDatePicker.SelectedDate = DateTime.Now.Date;
                    StatusComboBox.SelectedValue = 1;
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки данных:\n" + ex.Message);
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
                    WorkTask task = new WorkTask
                    {
                        RoadObjectID = (int)RoadObjectComboBox.SelectedValue,
                        TaskDate = TaskDatePicker.SelectedDate.Value.Date,
                        StartTime = start,
                        EndTime = end,
                        Description = string.IsNullOrWhiteSpace(description) ? null : description,
                        StatusID = (int)StatusComboBox.SelectedValue,
                        CreatedDate = DateTime.Now
                    };

                    db.WorkTasks.Add(task);
                    db.SaveChanges();

                    foreach (Specialist selectedSpecialist in SpecialistsListBox.SelectedItems)
                    {
                        WorkTaskSpecialist taskSpecialist = new WorkTaskSpecialist
                        {
                            WorkTaskID = task.ID,
                            SpecialistID = selectedSpecialist.ID,
                            Comment = null
                        };

                        db.WorkTaskSpecialists.Add(taskSpecialist);
                    }

                    db.SaveChanges();
                }

                IsSaved = true;

                MessageHelper.ShowInfo("Задание успешно добавлено.");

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

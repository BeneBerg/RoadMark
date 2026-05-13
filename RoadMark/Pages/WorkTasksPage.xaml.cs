using RoadMark.Helpers;
using RoadMark.Models;
using RoadMark.Windows;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace RoadMark.Pages
{
    public partial class WorkTasksPage : Page
    {
        private List<WorkTask> _workTasks;

        public WorkTasksPage()
        {
            InitializeComponent();

            LoadFilters();
            LoadWorkTasks();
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

                    RoadObjectFilterComboBox.ItemsSource = roadObjects;
                    RoadObjectFilterComboBox.SelectedValue = 0;

                    var statuses = db.WorkTaskStatuses
                        .OrderBy(s => s.ID)
                        .ToList();

                    statuses.Insert(0, new WorkTaskStatus
                    {
                        ID = 0,
                        StatusName = "Все статусы"
                    });

                    StatusFilterComboBox.ItemsSource = statuses;
                    StatusFilterComboBox.SelectedValue = 0;
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки фильтров:\n" + ex.Message);
            }
        }

        private void LoadWorkTasks()
        {
            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    _workTasks = db.WorkTasks
                        .Include(t => t.RoadObject)
                        .Include(t => t.WorkTaskStatus)
                        .Include(t => t.WorkTaskSpecialists.Select(x => x.Specialist))
                        .OrderByDescending(t => t.TaskDate)
                        .ThenBy(t => t.StartTime)
                        .ToList();

                    ApplyFilters();
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки заданий:\n" + ex.Message);
            }
        }

        private void ApplyFilters()
        {
            if (_workTasks == null)
                return;

            IEnumerable<WorkTask> result = _workTasks;

            string search = SearchTextBox.Text.Trim().ToLower();

            if (!string.IsNullOrWhiteSpace(search))
            {
                result = result.Where(t =>
                    (t.Description != null && t.Description.ToLower().Contains(search)) ||
                    (t.RoadObject != null && t.RoadObject.ObjectName.ToLower().Contains(search)) ||
                    (t.RoadObject != null && t.RoadObject.Address.ToLower().Contains(search)));
            }

            if (RoadObjectFilterComboBox.SelectedValue != null)
            {
                int roadObjectId;

                if (int.TryParse(RoadObjectFilterComboBox.SelectedValue.ToString(), out roadObjectId))
                {
                    if (roadObjectId != 0)
                    {
                        result = result.Where(t => t.RoadObjectID == roadObjectId);
                    }
                }
            }

            if (StatusFilterComboBox.SelectedValue != null)
            {
                int statusId;

                if (int.TryParse(StatusFilterComboBox.SelectedValue.ToString(), out statusId))
                {
                    if (statusId != 0)
                    {
                        result = result.Where(t => t.StatusID == statusId);
                    }
                }
            }

            WorkTasksDataGrid.ItemsSource = result.ToList();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void RoadObjectFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void StatusFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadFilters();
            LoadWorkTasks();
        }

        private void AddWorkTaskButton_Click(object sender, RoutedEventArgs e)
        {
            AddWorkTaskWindow window = new AddWorkTaskWindow();
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();

            if (window.IsSaved)
            {
                LoadFilters();
                LoadWorkTasks();
            }
        }

        private void EditWorkTaskButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
                return;

            WorkTask selectedTask = button.DataContext as WorkTask;

            if (selectedTask == null)
            {
                MessageHelper.ShowError("Не удалось определить выбранное задание.");
                return;
            }

            EditWorkTaskWindow window = new EditWorkTaskWindow(selectedTask.ID);
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();

            if (window.IsSaved)
            {
                LoadFilters();
                LoadWorkTasks();
            }
        }

        private void DeleteWorkTaskButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
                return;

            WorkTask selectedTask = button.DataContext as WorkTask;

            if (selectedTask == null)
            {
                MessageHelper.ShowError("Не удалось определить выбранное задание.");
                return;
            }

            bool confirmed = MessageHelper.ShowConfirm(
                "Вы действительно хотите удалить выбранное задание?\n\n" +
                selectedTask.RoadObjectName + " от " + selectedTask.TaskDate.ToString("dd.MM.yyyy"));

            if (!confirmed)
                return;

            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    var task = db.WorkTasks
                        .FirstOrDefault(t => t.ID == selectedTask.ID);

                    if (task == null)
                    {
                        MessageHelper.ShowError("Задание не найдено.");
                        return;
                    }

                    db.WorkTasks.Remove(task);
                    db.SaveChanges();
                }

                MessageHelper.ShowInfo("Задание успешно удалено.");
                LoadWorkTasks();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка удаления задания:\n" + ex.Message);
            }
        }
    }
}

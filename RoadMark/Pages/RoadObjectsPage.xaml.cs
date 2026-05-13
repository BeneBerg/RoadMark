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
    public partial class RoadObjectsPage : Page
    {
        private List<RoadObject> _roadObjects;

        public RoadObjectsPage()
        {
            InitializeComponent();

            LoadFilters();
            LoadRoadObjects();
        }

        private void LoadFilters()
        {
            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    var markingTypes = db.MarkingTypes
                        .OrderBy(m => m.TypeName)
                        .ToList();

                    markingTypes.Insert(0, new MarkingType
                    {
                        ID = 0,
                        TypeName = "Все виды разметки"
                    });

                    MarkingTypeFilterComboBox.ItemsSource = markingTypes;
                    MarkingTypeFilterComboBox.SelectedValue = 0;

                    var statuses = db.ObjectStatuses
                        .OrderBy(s => s.ID)
                        .ToList();

                    statuses.Insert(0, new ObjectStatus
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

        private void LoadRoadObjects()
        {
            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    _roadObjects = db.RoadObjects
                        .Include(o => o.MarkingType)
                        .Include(o => o.ObjectStatus)
                        .OrderByDescending(o => o.CreatedDate)
                        .ToList();

                    ApplyFilters();
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки объектов:\n" + ex.Message);
            }
        }

        private void ApplyFilters()
        {
            if (_roadObjects == null)
                return;

            IEnumerable<RoadObject> result = _roadObjects;

            string search = SearchTextBox.Text.Trim().ToLower();

            if (!string.IsNullOrWhiteSpace(search))
            {
                result = result.Where(o =>
                    (o.ObjectName != null && o.ObjectName.ToLower().Contains(search)) ||
                    (o.Address != null && o.Address.ToLower().Contains(search)) ||
                    (o.Description != null && o.Description.ToLower().Contains(search)));
            }

            if (MarkingTypeFilterComboBox.SelectedValue != null)
            {
                int markingTypeId;

                if (int.TryParse(MarkingTypeFilterComboBox.SelectedValue.ToString(), out markingTypeId))
                {
                    if (markingTypeId != 0)
                    {
                        result = result.Where(o => o.MarkingTypeID == markingTypeId);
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
                        result = result.Where(o => o.StatusID == statusId);
                    }
                }
            }

            RoadObjectsDataGrid.ItemsSource = result.ToList();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void MarkingTypeFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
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
            LoadRoadObjects();
        }

        private void AddRoadObjectButton_Click(object sender, RoutedEventArgs e)
        {
            AddRoadObjectWindow window = new AddRoadObjectWindow();
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();

            if (window.IsSaved)
            {
                LoadFilters();
                LoadRoadObjects();
            }
        }

        private void EditRoadObjectButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
                return;

            RoadObject selectedObject = button.DataContext as RoadObject;

            if (selectedObject == null)
            {
                MessageHelper.ShowError("Не удалось определить выбранный объект.");
                return;
            }

            EditRoadObjectWindow window = new EditRoadObjectWindow(selectedObject.ID);
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();

            if (window.IsSaved)
            {
                LoadFilters();
                LoadRoadObjects();
            }
        }

        private void DeleteRoadObjectButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
                return;

            RoadObject selectedObject = button.DataContext as RoadObject;

            if (selectedObject == null)
            {
                MessageHelper.ShowError("Не удалось определить выбранный объект.");
                return;
            }

            bool confirmed = MessageHelper.ShowConfirm(
                "Вы действительно хотите удалить объект?\n\n" +
                selectedObject.ObjectName);

            if (!confirmed)
                return;

            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    bool isUsed = db.WorkTasks
                        .Any(t => t.RoadObjectID == selectedObject.ID);

                    if (isUsed)
                    {
                        MessageHelper.ShowError(
                            "Нельзя удалить объект, потому что по нему уже созданы задания.\n\n" +
                            "Это необходимо для сохранения истории работ и корректности отчётов.");
                        return;
                    }

                    var roadObject = db.RoadObjects
                        .FirstOrDefault(o => o.ID == selectedObject.ID);

                    if (roadObject == null)
                    {
                        MessageHelper.ShowError("Объект не найден.");
                        return;
                    }

                    db.RoadObjects.Remove(roadObject);
                    db.SaveChanges();
                }

                MessageHelper.ShowInfo("Объект успешно удалён.");
                LoadRoadObjects();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка удаления объекта:\n" + ex.Message);
            }
        }
    }
}
using RoadMark.Helpers;
using RoadMark.Models;
using RoadMark.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace RoadMark.Pages
{
    public partial class ReferencesPage : Page
    {
        private List<Position> _positions;
        private List<MarkingType> _markingTypes;

        public ReferencesPage()
        {
            InitializeComponent();

            LoadPositions();
            LoadMarkingTypes();
        }

        // =========================
        // ДОЛЖНОСТИ
        // =========================

        private void LoadPositions()
        {
            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    _positions = db.Positions
                        .OrderBy(p => p.PositionName)
                        .ToList();

                    ApplyPositionFilters();
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки должностей:\n" + ex.Message);
            }
        }

        private void ApplyPositionFilters()
        {
            if (_positions == null)
                return;

            IEnumerable<Position> result = _positions;

            string search = PositionSearchTextBox.Text.Trim().ToLower();

            if (!string.IsNullOrWhiteSpace(search))
            {
                result = result.Where(p =>
                    (p.PositionName != null && p.PositionName.ToLower().Contains(search)) ||
                    (p.Description != null && p.Description.ToLower().Contains(search)));
            }

            PositionsDataGrid.ItemsSource = result.ToList();
        }

        private void PositionSearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyPositionFilters();
        }

        private void RefreshPositionsButton_Click(object sender, RoutedEventArgs e)
        {
            LoadPositions();
        }

        

        

       

        // =========================
        // ВИДЫ РАЗМЕТКИ
        // =========================

        private void LoadMarkingTypes()
        {
            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    _markingTypes = db.MarkingTypes
                        .OrderBy(m => m.TypeName)
                        .ToList();

                    ApplyMarkingTypeFilters();
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки видов разметки:\n" + ex.Message);
            }
        }

        private void ApplyMarkingTypeFilters()
        {
            if (_markingTypes == null)
                return;

            IEnumerable<MarkingType> result = _markingTypes;

            string search = MarkingTypeSearchTextBox.Text.Trim().ToLower();

            if (!string.IsNullOrWhiteSpace(search))
            {
                result = result.Where(m =>
                    (m.TypeName != null && m.TypeName.ToLower().Contains(search)) ||
                    (m.Description != null && m.Description.ToLower().Contains(search)));
            }

            MarkingTypesDataGrid.ItemsSource = result.ToList();
        }

        private void MarkingTypeSearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyMarkingTypeFilters();
        }

        private void RefreshMarkingTypesButton_Click(object sender, RoutedEventArgs e)
        {
            LoadMarkingTypes();
        }

        private void AddMarkingTypeButton_Click(object sender, RoutedEventArgs e)
        {
            AddMarkingTypeWindow window = new AddMarkingTypeWindow();
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();

            if (window.IsSaved)
            {
                LoadMarkingTypes();
            }
        }

        private void EditMarkingTypeButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
                return;

            MarkingType selectedMarkingType = button.DataContext as MarkingType;

            if (selectedMarkingType == null)
            {
                MessageHelper.ShowError("Не удалось определить выбранный вид разметки.");
                return;
            }

            EditMarkingTypeWindow window = new EditMarkingTypeWindow(selectedMarkingType.ID);
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();

            if (window.IsSaved)
            {
                LoadMarkingTypes();
            }
        }

        private void DeleteMarkingTypeButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
                return;

            MarkingType selectedMarkingType = button.DataContext as MarkingType;

            if (selectedMarkingType == null)
            {
                MessageHelper.ShowError("Не удалось определить выбранный вид разметки.");
                return;
            }

            bool confirmed = MessageHelper.ShowConfirm(
                "Вы действительно хотите удалить вид разметки?\n\n" +
                selectedMarkingType.TypeName);

            if (!confirmed)
                return;

            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    bool isUsed = db.RoadObjects
                        .Any(o => o.MarkingTypeID == selectedMarkingType.ID);

                    if (isUsed)
                    {
                        MessageHelper.ShowError(
                            "Нельзя удалить вид разметки, потому что он используется у одного или нескольких объектов.");
                        return;
                    }

                    var markingType = db.MarkingTypes
                        .FirstOrDefault(m => m.ID == selectedMarkingType.ID);

                    if (markingType == null)
                    {
                        MessageHelper.ShowError("Вид разметки не найден.");
                        return;
                    }

                    db.MarkingTypes.Remove(markingType);
                    db.SaveChanges();
                }

                MessageHelper.ShowInfo("Вид разметки успешно удалён.");
                LoadMarkingTypes();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка удаления вида разметки:\n" + ex.Message);
            }
        }
    }
}

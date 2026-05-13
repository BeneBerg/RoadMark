using RoadMark.Helpers;
using RoadMark.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using RoadMark.Windows;


namespace RoadMark.Pages
{
    public partial class SpecialistsPage : Page
    {
        private List<Specialist> _specialists;

        public SpecialistsPage()
        {
            InitializeComponent();
            LoadPositions();
            LoadSpecialists();
        }

        private void LoadPositions()
        {
            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    var positions = db.Positions
                        .OrderBy(p => p.PositionName)
                        .ToList();

                    positions.Insert(0, new Position
                    {
                        ID = 0,
                        PositionName = "Все должности"
                    });

                    PositionFilterComboBox.ItemsSource = positions;
                    PositionFilterComboBox.SelectedValue = 0;
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки должностей:\n" + ex.Message);
            }
        }

        private void LoadSpecialists()
        {
            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    _specialists = db.Specialists
                        .Include(s => s.Position)
                        .OrderBy(s => s.Surname)
                        .ThenBy(s => s.FirstName)
                        .ToList();

                    ApplyFilters();
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки специалистов:\n" + ex.Message);
            }
        }

        private void ApplyFilters()
        {
            if (_specialists == null)
                return;

            IEnumerable<Specialist> result = _specialists;

            string search = SearchTextBox.Text.Trim().ToLower();

            if (!string.IsNullOrWhiteSpace(search))
            {
                result = result.Where(s =>
                    (s.Surname != null && s.Surname.ToLower().Contains(search)) ||
                    (s.FirstName != null && s.FirstName.ToLower().Contains(search)) ||
                    (s.Patronymic != null && s.Patronymic.ToLower().Contains(search)) ||
                    (s.Phone != null && s.Phone.ToLower().Contains(search)));
            }

            if (PositionFilterComboBox.SelectedValue != null)
            {
                int positionId;

                if (int.TryParse(PositionFilterComboBox.SelectedValue.ToString(), out positionId))
                {
                    if (positionId != 0)
                    {
                        result = result.Where(s => s.PositionID == positionId);
                    }
                }
            }

            SpecialistsDataGrid.ItemsSource = result.ToList();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void PositionFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadSpecialists();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            AddSpecialistWindow window = new AddSpecialistWindow();
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();

            if (window.IsSaved)
            {
                LoadSpecialists();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
                return;

            Specialist selectedSpecialist = button.DataContext as Specialist;

            if (selectedSpecialist == null)
            {
                MessageHelper.ShowError("Не удалось определить выбранного специалиста.");
                return;
            }

            EditSpecialistWindow window = new EditSpecialistWindow(selectedSpecialist.ID);
            window.Owner = Window.GetWindow(this);
            window.ShowDialog();

            if (window.IsSaved)
            {
                LoadSpecialists();
            }
        }

        private void ChangeActiveStatusButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
                return;

            Specialist selectedSpecialist = button.DataContext as Specialist;

            if (selectedSpecialist == null)
            {
                MessageHelper.ShowError("Не удалось определить выбранного специалиста.");
                return;
            }

            bool newStatus = !selectedSpecialist.IsActive;

            string actionText = newStatus ? "активировать" : "деактивировать";

            bool confirmed = MessageHelper.ShowConfirm(
                "Вы действительно хотите " + actionText + " специалиста:\n" +
                selectedSpecialist.FullName + "?");

            if (!confirmed)
                return;

            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    var specialist = db.Specialists
                        .FirstOrDefault(s => s.ID == selectedSpecialist.ID);

                    if (specialist == null)
                    {
                        MessageHelper.ShowError("Специалист не найден.");
                        return;
                    }

                    specialist.IsActive = newStatus;
                    db.SaveChanges();
                }

                if (newStatus)
                {
                    MessageHelper.ShowInfo("Специалист успешно активирован.");
                }
                else
                {
                    MessageHelper.ShowInfo("Специалист успешно деактивирован.");
                }

                LoadSpecialists();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка изменения статуса специалиста:\n" + ex.Message);
            }
        }

        private void ActivityFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }
    }
}
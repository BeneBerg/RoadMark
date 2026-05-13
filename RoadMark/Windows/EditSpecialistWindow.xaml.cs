using RoadMark.Helpers;
using RoadMark.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace RoadMark.Windows
{
    public partial class EditSpecialistWindow : Window
    {
        private readonly int _specialistId;

        public bool IsSaved { get; private set; }

        public EditSpecialistWindow(int specialistId)
        {
            InitializeComponent();

            _specialistId = specialistId;

            LoadPositions();
            LoadSpecialist();
        }

        private void LoadPositions()
        {
            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    PositionComboBox.ItemsSource = db.Positions
                        .OrderBy(p => p.PositionName)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки должностей:\n" + ex.Message);
            }
        }

        private void LoadSpecialist()
        {
            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    var specialist = db.Specialists
                        .FirstOrDefault(s => s.ID == _specialistId);

                    if (specialist == null)
                    {
                        MessageHelper.ShowError("Специалист не найден.");
                        Close();
                        return;
                    }

                    SurnameTextBox.Text = specialist.Surname;
                    FirstNameTextBox.Text = specialist.FirstName;
                    PatronymicTextBox.Text = specialist.Patronymic;
                    PhoneTextBox.Text = specialist.Phone;
                    PositionComboBox.SelectedValue = specialist.PositionID;
                    ExperienceTextBox.Text = specialist.Experience.ToString();
                    IsActiveCheckBox.IsChecked = specialist.IsActive;
                    NotesTextBox.Text = specialist.Notes;
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки специалиста:\n" + ex.Message);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string surname = SurnameTextBox.Text.Trim();
            string firstName = FirstNameTextBox.Text.Trim();
            string patronymic = PatronymicTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();
            string experienceText = ExperienceTextBox.Text.Trim();
            string notes = NotesTextBox.Text.Trim();

            List<string> errors = ValidationHelper.ValidateSpecialist(
                surname,
                firstName,
                patronymic,
                phone,
                PositionComboBox.SelectedItem,
                experienceText);

            if (errors.Any())
            {
                MessageHelper.ShowValidationErrors(errors);
                return;
            }

            try
            {
                int positionId = (int)PositionComboBox.SelectedValue;
                int experience = int.Parse(experienceText);

                using (var db = new RoadMarkingManagementEntities())
                {
                    var specialist = db.Specialists
                        .FirstOrDefault(s => s.ID == _specialistId);

                    if (specialist == null)
                    {
                        MessageHelper.ShowError("Специалист не найден.");
                        return;
                    }

                    specialist.Surname = surname;
                    specialist.FirstName = firstName;
                    specialist.Patronymic = string.IsNullOrWhiteSpace(patronymic) ? null : patronymic;
                    specialist.Phone = phone;
                    specialist.PositionID = positionId;
                    specialist.Experience = experience;
                    specialist.IsActive = IsActiveCheckBox.IsChecked == true;
                    specialist.Notes = string.IsNullOrWhiteSpace(notes) ? null : notes;

                    db.SaveChanges();
                }

                IsSaved = true;

                MessageHelper.ShowInfo("Данные специалиста успешно обновлены.");

                Close();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка сохранения изменений:\n" + ex.Message);
            }
        }

        private void ExperienceTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}

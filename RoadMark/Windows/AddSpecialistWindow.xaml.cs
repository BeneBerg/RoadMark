using RoadMark.Helpers;
using RoadMark.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Text.RegularExpressions;
using System.Windows.Input;

namespace RoadMark.Windows
{
    public partial class AddSpecialistWindow : Window
    {
        public bool IsSaved { get; private set; }

        public AddSpecialistWindow()
        {
            InitializeComponent();
            LoadPositions();
        }

        private void ExperienceTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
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
                int experience = int.Parse(experienceText);
                int positionId = (int)PositionComboBox.SelectedValue;

                using (var db = new RoadMarkingManagementEntities())
                {
                    Specialist specialist = new Specialist
                    {
                        Surname = surname,
                        FirstName = firstName,
                        Patronymic = string.IsNullOrWhiteSpace(patronymic) ? null : patronymic,
                        Phone = phone,
                        PositionID = positionId,
                        Experience = experience,
                        IsActive = IsActiveCheckBox.IsChecked == true,
                        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes
                    };

                    db.Specialists.Add(specialist);
                    db.SaveChanges();
                }

                IsSaved = true;

                MessageHelper.ShowInfo("Специалист успешно добавлен.");

                Close();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка сохранения специалиста:\n" + ex.Message);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
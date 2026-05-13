using RoadMark.Helpers;
using RoadMark.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace RoadMark.Windows
{
    public partial class AddRoadObjectWindow : Window
    {
        public bool IsSaved { get; private set; }

        public AddRoadObjectWindow()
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
                    MarkingTypeComboBox.ItemsSource = db.MarkingTypes
                        .OrderBy(m => m.TypeName)
                        .ToList();

                    StatusComboBox.ItemsSource = db.ObjectStatuses
                        .OrderBy(s => s.ID)
                        .ToList();

                    StatusComboBox.SelectedValue = 1;
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки справочников:\n" + ex.Message);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string objectName = ObjectNameTextBox.Text.Trim();
            string address = AddressTextBox.Text.Trim();
            string description = DescriptionTextBox.Text.Trim();

            List<string> errors = ValidationHelper.ValidateRoadObject(
                objectName,
                address,
                MarkingTypeComboBox.SelectedItem,
                StatusComboBox.SelectedItem);

            if (errors.Any())
            {
                MessageHelper.ShowValidationErrors(errors);
                return;
            }

            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    RoadObject roadObject = new RoadObject
                    {
                        ObjectName = objectName,
                        Address = address,
                        Description = string.IsNullOrWhiteSpace(description) ? null : description,
                        MarkingTypeID = (int)MarkingTypeComboBox.SelectedValue,
                        StatusID = (int)StatusComboBox.SelectedValue,
                        CreatedDate = DateTime.Now.Date
                    };

                    db.RoadObjects.Add(roadObject);
                    db.SaveChanges();
                }

                IsSaved = true;

                MessageHelper.ShowInfo("Объект успешно добавлен.");

                Close();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка сохранения объекта:\n" + ex.Message);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}

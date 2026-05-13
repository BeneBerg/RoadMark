using RoadMark.Helpers;
using RoadMark.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace RoadMark.Windows
{
    public partial class EditRoadObjectWindow : Window
    {
        private readonly int _roadObjectId;

        public bool IsSaved { get; private set; }

        public EditRoadObjectWindow(int roadObjectId)
        {
            InitializeComponent();

            _roadObjectId = roadObjectId;

            LoadComboBoxes();
            LoadRoadObject();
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
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки справочников:\n" + ex.Message);
            }
        }

        private void LoadRoadObject()
        {
            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    var roadObject = db.RoadObjects
                        .FirstOrDefault(o => o.ID == _roadObjectId);

                    if (roadObject == null)
                    {
                        MessageHelper.ShowError("Объект не найден.");
                        Close();
                        return;
                    }

                    ObjectNameTextBox.Text = roadObject.ObjectName;
                    AddressTextBox.Text = roadObject.Address;
                    DescriptionTextBox.Text = roadObject.Description;
                    MarkingTypeComboBox.SelectedValue = roadObject.MarkingTypeID;
                    StatusComboBox.SelectedValue = roadObject.StatusID;
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки объекта:\n" + ex.Message);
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
                    var roadObject = db.RoadObjects
                        .FirstOrDefault(o => o.ID == _roadObjectId);

                    if (roadObject == null)
                    {
                        MessageHelper.ShowError("Объект не найден.");
                        return;
                    }

                    roadObject.ObjectName = objectName;
                    roadObject.Address = address;
                    roadObject.Description = string.IsNullOrWhiteSpace(description) ? null : description;
                    roadObject.MarkingTypeID = (int)MarkingTypeComboBox.SelectedValue;
                    roadObject.StatusID = (int)StatusComboBox.SelectedValue;

                    db.SaveChanges();
                }

                IsSaved = true;

                MessageHelper.ShowInfo("Объект успешно обновлён.");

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

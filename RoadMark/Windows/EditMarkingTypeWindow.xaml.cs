using RoadMark.Helpers;
using RoadMark.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace RoadMark.Windows
{
    public partial class EditMarkingTypeWindow : Window
    {
        private readonly int _markingTypeId;

        public bool IsSaved { get; private set; }

        public EditMarkingTypeWindow(int markingTypeId)
        {
            InitializeComponent();

            _markingTypeId = markingTypeId;

            LoadMarkingType();
        }

        private void LoadMarkingType()
        {
            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    var markingType = db.MarkingTypes
                        .FirstOrDefault(m => m.ID == _markingTypeId);

                    if (markingType == null)
                    {
                        MessageHelper.ShowError("Вид разметки не найден.");
                        Close();
                        return;
                    }

                    TypeNameTextBox.Text = markingType.TypeName;
                    DescriptionTextBox.Text = markingType.Description;
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки вида разметки:\n" + ex.Message);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string typeName = TypeNameTextBox.Text.Trim();
            string description = DescriptionTextBox.Text.Trim();

            List<string> errors = ValidationHelper.ValidateMarkingType(typeName, description);

            if (errors.Any())
            {
                MessageHelper.ShowValidationErrors(errors);
                return;
            }

            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    bool exists = db.MarkingTypes
                        .Any(m => m.ID != _markingTypeId &&
                                  m.TypeName.ToLower() == typeName.ToLower());

                    if (exists)
                    {
                        MessageHelper.ShowError("Вид разметки с таким названием уже существует.");
                        return;
                    }

                    var markingType = db.MarkingTypes
                        .FirstOrDefault(m => m.ID == _markingTypeId);

                    if (markingType == null)
                    {
                        MessageHelper.ShowError("Вид разметки не найден.");
                        return;
                    }

                    markingType.TypeName = typeName;
                    markingType.Description = string.IsNullOrWhiteSpace(description) ? null : description;

                    db.SaveChanges();
                }

                IsSaved = true;

                MessageHelper.ShowInfo("Вид разметки успешно обновлён.");

                Close();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка сохранения вида разметки:\n" + ex.Message);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}

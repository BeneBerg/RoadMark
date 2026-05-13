using RoadMark.Helpers;
using RoadMark.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace RoadMark.Windows
{
    public partial class AddMarkingTypeWindow : Window
    {
        public bool IsSaved { get; private set; }

        public AddMarkingTypeWindow()
        {
            InitializeComponent();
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
                        .Any(m => m.TypeName.ToLower() == typeName.ToLower());

                    if (exists)
                    {
                        MessageHelper.ShowError("Вид разметки с таким названием уже существует.");
                        return;
                    }

                    MarkingType markingType = new MarkingType
                    {
                        TypeName = typeName,
                        Description = string.IsNullOrWhiteSpace(description) ? null : description
                    };

                    db.MarkingTypes.Add(markingType);
                    db.SaveChanges();
                }

                IsSaved = true;

                MessageHelper.ShowInfo("Вид разметки успешно добавлен.");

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

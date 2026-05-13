using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace RoadMark.Helpers
{
    public static class MessageHelper
    {
        public static void ShowValidationErrors(List<string> errors)
        {
            if (errors == null || !errors.Any())
                return;

            MessageBox.Show(
                string.Join("\n", errors),
                "Ошибка ввода",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }

        public static void ShowError(string message)
        {
            MessageBox.Show(
                message,
                "Ошибка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }

        public static void ShowInfo(string message)
        {
            MessageBox.Show(
                message,
                "Информация",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        public static bool ShowConfirm(string message)
        {
            MessageBoxResult result = MessageBox.Show(
                message,
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            return result == MessageBoxResult.Yes;
        }
    }
}

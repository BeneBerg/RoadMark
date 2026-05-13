using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace RoadMark.Helpers
{
    public static class ValidationHelper
    {
        public static bool IsEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        public static bool HasMinLength(string value, int minLength)
        {
            if (value == null)
                return false;

            return value.Trim().Length >= minLength;
        }

        public static bool HasMaxLength(string value, int maxLength)
        {
            if (value == null)
                return true;

            return value.Trim().Length <= maxLength;
        }

        public static bool IsOnlyLetters(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return Regex.IsMatch(value.Trim(), @"^[А-Яа-яЁёA-Za-z\s\-]+$");
        }

        public static bool IsPhone(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return Regex.IsMatch(value.Trim(), @"^\+?[0-9\s\-\(\)]{10,20}$");
        }

        public static bool IsPositiveNumber(int value)
        {
            return value >= 0;
        }

        public static List<string> ValidateLogin(string login, string password)
        {
            List<string> errors = new List<string>();

            if (IsEmpty(login))
            {
                errors.Add("Введите логин.");
            }
            else
            {
                if (!HasMinLength(login, 3))
                    errors.Add("Логин должен содержать не менее 3 символов.");

                if (!HasMaxLength(login, 50))
                    errors.Add("Логин не должен превышать 50 символов.");
            }

            if (IsEmpty(password))
            {
                errors.Add("Введите пароль.");
            }
            else
            {
                if (!HasMinLength(password, 3))
                    errors.Add("Пароль должен содержать не менее 3 символов.");

                if (!HasMaxLength(password, 100))
                    errors.Add("Пароль не должен превышать 100 символов.");
            }

            return errors;
        }

        public static List<string> ValidateSpecialist(
            string surname,
            string firstName,
            string patronymic,
            string phone,
            object position,
            string experienceText)
        {
            List<string> errors = new List<string>();

            if (IsEmpty(surname))
            {
                errors.Add("Введите фамилию специалиста.");
            }
            else if (!IsOnlyLetters(surname))
            {
                errors.Add("Фамилия должна содержать только буквы.");
            }

            if (IsEmpty(firstName))
            {
                errors.Add("Введите имя специалиста.");
            }
            else if (!IsOnlyLetters(firstName))
            {
                errors.Add("Имя должно содержать только буквы.");
            }

            if (!IsEmpty(patronymic) && !IsOnlyLetters(patronymic))
            {
                errors.Add("Отчество должно содержать только буквы.");
            }

            if (IsEmpty(phone))
            {
                errors.Add("Введите номер телефона.");
            }
            else if (!IsPhone(phone))
            {
                errors.Add("Введите корректный номер телефона.");
            }

            if (position == null)
            {
                errors.Add("Выберите должность.");
            }

            if (IsEmpty(experienceText))
            {
                errors.Add("Введите стаж работы.");
            }
            else
            {
                int experience;

                if (!int.TryParse(experienceText, out experience))
                {
                    errors.Add("Стаж должен быть числом.");
                }
                else if (experience < 0)
                {
                    errors.Add("Стаж не может быть отрицательным.");
                }
                else if (experience > 60)
                {
                    errors.Add("Стаж не может быть больше 60 лет.");
                }
            }

            return errors;
        }

        public static List<string> ValidateRoadObject(
           string objectName,
           string address,
           object markingType,
           object status)
        {
            List<string> errors = new List<string>();

            if (IsEmpty(objectName))
            {
                errors.Add("Введите название объекта.");
            }
            else
            {
                if (!HasMinLength(objectName, 3))
                    errors.Add("Название объекта должно содержать не менее 3 символов.");

                if (!HasMaxLength(objectName, 150))
                    errors.Add("Название объекта не должно превышать 150 символов.");
            }

            if (IsEmpty(address))
            {
                errors.Add("Введите адрес объекта.");
            }
            else
            {
                if (!HasMinLength(address, 5))
                    errors.Add("Адрес объекта должен содержать не менее 5 символов.");

                if (!HasMaxLength(address, 250))
                    errors.Add("Адрес объекта не должен превышать 250 символов.");
            }

            if (markingType == null)
                errors.Add("Выберите вид разметки.");

            if (status == null)
                errors.Add("Выберите статус объекта.");

            return errors;
        }

        public static List<string> ValidateWorkTask(
            object roadObject,
            DateTime? taskDate,
            string startTime,
            string endTime,
            object status)
        {
            List<string> errors = new List<string>();

            if (roadObject == null)
                errors.Add("Выберите объект.");

            if (taskDate == null)
                errors.Add("Выберите дату выполнения.");

            if (IsEmpty(startTime))
                errors.Add("Введите время начала.");

            if (IsEmpty(endTime))
                errors.Add("Введите время окончания.");

            TimeSpan start;
            TimeSpan end;

            bool startIsValid = TimeSpan.TryParse(startTime, out start);
            bool endIsValid = TimeSpan.TryParse(endTime, out end);

            if (!IsEmpty(startTime) && !startIsValid)
                errors.Add("Время начала указано некорректно. Пример: 09:00.");

            if (!IsEmpty(endTime) && !endIsValid)
                errors.Add("Время окончания указано некорректно. Пример: 15:30.");

            if (startIsValid && endIsValid && end <= start)
                errors.Add("Время окончания должно быть позже времени начала.");

            if (status == null)
                errors.Add("Выберите статус задания.");

            return errors;
        }

        public static List<string> ValidateMarkingType(string typeName, string description)
        {
            List<string> errors = new List<string>();

            if (IsEmpty(typeName))
            {
                errors.Add("Введите название вида разметки.");
            }
            else
            {
                if (!HasMinLength(typeName, 3))
                    errors.Add("Название вида разметки должно содержать не менее 3 символов.");

                if (!HasMaxLength(typeName, 100))
                    errors.Add("Название вида разметки не должно превышать 100 символов.");
            }

            if (!IsEmpty(description) && !HasMaxLength(description, 300))
            {
                errors.Add("Описание вида разметки не должно превышать 300 символов.");
            }

            return errors;
        }

       

       
    }

}

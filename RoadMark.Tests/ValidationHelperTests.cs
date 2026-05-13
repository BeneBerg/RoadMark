using Microsoft.VisualStudio.TestTools.UnitTesting;
using RoadMark.Helpers;
using System;
using System.Collections.Generic;

namespace RoadMark.Tests
{
    [TestClass]
    public class ValidationHelperTests
    {
        // =========================
        // ValidateLogin
        // =========================

        [TestMethod]
        public void ValidateLogin_EmptyLoginAndPassword_ReturnsErrors()
        {
            // Arrange
            string login = "";
            string password = "";

            // Act
            List<string> errors = ValidationHelper.ValidateLogin(login, password);

            // Assert
            Assert.IsTrue(errors.Count > 0);
            CollectionAssert.Contains(errors, "Введите логин.");
            CollectionAssert.Contains(errors, "Введите пароль.");
        }

        [TestMethod]
        public void ValidateLogin_ShortLoginAndPassword_ReturnsErrors()
        {
            // Arrange
            string login = "ad";
            string password = "12";

            // Act
            List<string> errors = ValidationHelper.ValidateLogin(login, password);

            // Assert
            Assert.IsTrue(errors.Count > 0);
            CollectionAssert.Contains(errors, "Логин должен содержать не менее 3 символов.");
            CollectionAssert.Contains(errors, "Пароль должен содержать не менее 3 символов.");
        }

        [TestMethod]
        public void ValidateLogin_CorrectData_ReturnsNoErrors()
        {
            // Arrange
            string login = "admin";
            string password = "12345";

            // Act
            List<string> errors = ValidationHelper.ValidateLogin(login, password);

            // Assert
            Assert.AreEqual(0, errors.Count);
        }

        // =========================
        // ValidateSpecialist
        // =========================

        [TestMethod]
        public void ValidateSpecialist_EmptyRequiredFields_ReturnsErrors()
        {
            // Arrange
            string surname = "";
            string firstName = "";
            string patronymic = "";
            string phone = "";
            object position = null;
            string experience = "";

            // Act
            List<string> errors = ValidationHelper.ValidateSpecialist(
                surname,
                firstName,
                patronymic,
                phone,
                position,
                experience);

            // Assert
            Assert.IsTrue(errors.Count > 0);
            CollectionAssert.Contains(errors, "Введите фамилию специалиста.");
            CollectionAssert.Contains(errors, "Введите имя специалиста.");
            CollectionAssert.Contains(errors, "Введите номер телефона.");
            CollectionAssert.Contains(errors, "Выберите должность.");
            CollectionAssert.Contains(errors, "Введите стаж работы.");
        }

        [TestMethod]
        public void ValidateSpecialist_SurnameWithNumbers_ReturnsError()
        {
            // Arrange
            string surname = "Иванов123";
            string firstName = "Иван";
            string patronymic = "Иванович";
            string phone = "+7 900 111-22-33";
            object position = new object();
            string experience = "5";

            // Act
            List<string> errors = ValidationHelper.ValidateSpecialist(
                surname,
                firstName,
                patronymic,
                phone,
                position,
                experience);

            // Assert
            CollectionAssert.Contains(errors, "Фамилия должна содержать только буквы.");
        }

        [TestMethod]
        public void ValidateSpecialist_FirstNameWithNumbers_ReturnsError()
        {
            // Arrange
            string surname = "Иванов";
            string firstName = "Иван123";
            string patronymic = "Иванович";
            string phone = "+7 900 111-22-33";
            object position = new object();
            string experience = "5";

            // Act
            List<string> errors = ValidationHelper.ValidateSpecialist(
                surname,
                firstName,
                patronymic,
                phone,
                position,
                experience);

            // Assert
            CollectionAssert.Contains(errors, "Имя должно содержать только буквы.");
        }

        [TestMethod]
        public void ValidateSpecialist_InvalidPhone_ReturnsError()
        {
            // Arrange
            string surname = "Иванов";
            string firstName = "Иван";
            string patronymic = "Иванович";
            string phone = "abc";
            object position = new object();
            string experience = "5";

            // Act
            List<string> errors = ValidationHelper.ValidateSpecialist(
                surname,
                firstName,
                patronymic,
                phone,
                position,
                experience);

            // Assert
            CollectionAssert.Contains(errors, "Введите корректный номер телефона.");
        }

        [TestMethod]
        public void ValidateSpecialist_ExperienceIsNotNumber_ReturnsError()
        {
            // Arrange
            string surname = "Иванов";
            string firstName = "Иван";
            string patronymic = "Иванович";
            string phone = "+7 900 111-22-33";
            object position = new object();
            string experience = "abc";

            // Act
            List<string> errors = ValidationHelper.ValidateSpecialist(
                surname,
                firstName,
                patronymic,
                phone,
                position,
                experience);

            // Assert
            CollectionAssert.Contains(errors, "Стаж должен быть числом.");
        }

        [TestMethod]
        public void ValidateSpecialist_NegativeExperience_ReturnsError()
        {
            // Arrange
            string surname = "Иванов";
            string firstName = "Иван";
            string patronymic = "Иванович";
            string phone = "+7 900 111-22-33";
            object position = new object();
            string experience = "-1";

            // Act
            List<string> errors = ValidationHelper.ValidateSpecialist(
                surname,
                firstName,
                patronymic,
                phone,
                position,
                experience);

            // Assert
            CollectionAssert.Contains(errors, "Стаж не может быть отрицательным.");
        }

        [TestMethod]
        public void ValidateSpecialist_TooLargeExperience_ReturnsError()
        {
            // Arrange
            string surname = "Иванов";
            string firstName = "Иван";
            string patronymic = "Иванович";
            string phone = "+7 900 111-22-33";
            object position = new object();
            string experience = "80";

            // Act
            List<string> errors = ValidationHelper.ValidateSpecialist(
                surname,
                firstName,
                patronymic,
                phone,
                position,
                experience);

            // Assert
            CollectionAssert.Contains(errors, "Стаж не может быть больше 60 лет.");
        }

        [TestMethod]
        public void ValidateSpecialist_CorrectData_ReturnsNoErrors()
        {
            // Arrange
            string surname = "Иванов";
            string firstName = "Иван";
            string patronymic = "Иванович";
            string phone = "+7 900 111-22-33";
            object position = new object();
            string experience = "5";

            // Act
            List<string> errors = ValidationHelper.ValidateSpecialist(
                surname,
                firstName,
                patronymic,
                phone,
                position,
                experience);

            // Assert
            Assert.AreEqual(0, errors.Count);
        }

        // =========================
        // ValidateRoadObject
        // =========================

        [TestMethod]
        public void ValidateRoadObject_EmptyRequiredFields_ReturnsErrors()
        {
            // Arrange
            string objectName = "";
            string address = "";
            object markingType = null;
            object status = null;

            // Act
            List<string> errors = ValidationHelper.ValidateRoadObject(
                objectName,
                address,
                markingType,
                status);

            // Assert
            Assert.IsTrue(errors.Count > 0);
            CollectionAssert.Contains(errors, "Введите название объекта.");
            CollectionAssert.Contains(errors, "Введите адрес объекта.");
            CollectionAssert.Contains(errors, "Выберите вид разметки.");
            CollectionAssert.Contains(errors, "Выберите статус объекта.");
        }

        [TestMethod]
        public void ValidateRoadObject_TooShortObjectName_ReturnsError()
        {
            // Arrange
            string objectName = "АБ";
            string address = "г. Москва, ул. Лесная";
            object markingType = new object();
            object status = new object();

            // Act
            List<string> errors = ValidationHelper.ValidateRoadObject(
                objectName,
                address,
                markingType,
                status);

            // Assert
            CollectionAssert.Contains(errors, "Название объекта должно содержать не менее 3 символов.");
        }

        [TestMethod]
        public void ValidateRoadObject_CorrectData_ReturnsNoErrors()
        {
            // Arrange
            string objectName = "Пешеходный переход у школы №5";
            string address = "г. Москва, ул. Центральная, д. 18";
            object markingType = new object();
            object status = new object();

            // Act
            List<string> errors = ValidationHelper.ValidateRoadObject(
                objectName,
                address,
                markingType,
                status);

            // Assert
            Assert.AreEqual(0, errors.Count);
        }

        // =========================
        // ValidateWorkTask
        // =========================

        [TestMethod]
        public void ValidateWorkTask_EmptyRequiredFields_ReturnsErrors()
        {
            // Arrange
            object roadObject = null;
            DateTime? taskDate = null;
            string startTime = "";
            string endTime = "";
            object status = null;

            // Act
            List<string> errors = ValidationHelper.ValidateWorkTask(
                roadObject,
                taskDate,
                startTime,
                endTime,
                status);

            // Assert
            Assert.IsTrue(errors.Count > 0);
            CollectionAssert.Contains(errors, "Выберите объект.");
            CollectionAssert.Contains(errors, "Выберите дату выполнения.");
            CollectionAssert.Contains(errors, "Введите время начала.");
            CollectionAssert.Contains(errors, "Введите время окончания.");
            CollectionAssert.Contains(errors, "Выберите статус задания.");
        }

        [TestMethod]
        public void ValidateWorkTask_InvalidStartTime_ReturnsError()
        {
            // Arrange
            object roadObject = new object();
            DateTime? taskDate = DateTime.Now.Date;
            string startTime = "abc";
            string endTime = "14:00";
            object status = new object();

            // Act
            List<string> errors = ValidationHelper.ValidateWorkTask(
                roadObject,
                taskDate,
                startTime,
                endTime,
                status);

            // Assert
            CollectionAssert.Contains(errors, "Время начала указано некорректно. Пример: 09:00.");
        }

        [TestMethod]
        public void ValidateWorkTask_InvalidEndTime_ReturnsError()
        {
            // Arrange
            object roadObject = new object();
            DateTime? taskDate = DateTime.Now.Date;
            string startTime = "09:00";
            string endTime = "abc";
            object status = new object();

            // Act
            List<string> errors = ValidationHelper.ValidateWorkTask(
                roadObject,
                taskDate,
                startTime,
                endTime,
                status);

            // Assert
            CollectionAssert.Contains(errors, "Время окончания указано некорректно. Пример: 15:30.");
        }

        [TestMethod]
        public void ValidateWorkTask_EndTimeEarlierThanStartTime_ReturnsError()
        {
            // Arrange
            object roadObject = new object();
            DateTime? taskDate = DateTime.Now.Date;
            string startTime = "15:00";
            string endTime = "09:00";
            object status = new object();

            // Act
            List<string> errors = ValidationHelper.ValidateWorkTask(
                roadObject,
                taskDate,
                startTime,
                endTime,
                status);

            // Assert
            CollectionAssert.Contains(errors, "Время окончания должно быть позже времени начала.");
        }

        [TestMethod]
        public void ValidateWorkTask_CorrectData_ReturnsNoErrors()
        {
            // Arrange
            object roadObject = new object();
            DateTime? taskDate = DateTime.Now.Date;
            string startTime = "09:00";
            string endTime = "14:00";
            object status = new object();

            // Act
            List<string> errors = ValidationHelper.ValidateWorkTask(
                roadObject,
                taskDate,
                startTime,
                endTime,
                status);

            // Assert
            Assert.AreEqual(0, errors.Count);
        }

        // =========================
        // ValidateMarkingType
        // =========================

        [TestMethod]
        public void ValidateMarkingType_EmptyName_ReturnsError()
        {
            // Arrange
            string typeName = "";
            string description = "";

            // Act
            List<string> errors = ValidationHelper.ValidateMarkingType(typeName, description);

            // Assert
            CollectionAssert.Contains(errors, "Введите название вида разметки.");
        }

        [TestMethod]
        public void ValidateMarkingType_TooShortName_ReturnsError()
        {
            // Arrange
            string typeName = "AB";
            string description = "";

            // Act
            List<string> errors = ValidationHelper.ValidateMarkingType(typeName, description);

            // Assert
            CollectionAssert.Contains(errors, "Название вида разметки должно содержать не менее 3 символов.");
        }

        [TestMethod]
        public void ValidateMarkingType_TooLongDescription_ReturnsError()
        {
            // Arrange
            string typeName = "Пешеходный переход";
            string description = new string('А', 301);

            // Act
            List<string> errors = ValidationHelper.ValidateMarkingType(typeName, description);

            // Assert
            CollectionAssert.Contains(errors, "Описание вида разметки не должно превышать 300 символов.");
        }

        [TestMethod]
        public void ValidateMarkingType_CorrectData_ReturnsNoErrors()
        {
            // Arrange
            string typeName = "Пешеходный переход";
            string description = "Нанесение или обновление разметки пешеходного перехода.";

            // Act
            List<string> errors = ValidationHelper.ValidateMarkingType(typeName, description);

            // Assert
            Assert.AreEqual(0, errors.Count);
        }
    }
}

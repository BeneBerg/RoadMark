using System;
using System.Collections.Generic;
using RoadMark.Helpers;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using RoadMark.Models;

namespace RoadMark.Pages
{
    public partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                using (var db = new RoadMarkingManagementEntities())
                {
                    DateTime today = DateTime.Now.Date;

                    int specialistsCount = db.Specialists.Count();
                    int activeSpecialistsCount = db.Specialists.Count(s => s.IsActive);
                    int roadObjectsCount = db.RoadObjects.Count();
                    int workTasksCount = db.WorkTasks.Count();

                    int todayTasksCount = db.WorkTasks
                        .Count(t => t.TaskDate == today);

                    int inProgressTasksCount = db.WorkTasks
                        .Count(t => t.WorkTaskStatus.StatusName == "В работе");

                    int completedTasksCount = db.WorkTasks
                        .Count(t => t.WorkTaskStatus.StatusName == "Выполнено");

                    int plannedTasksCount = db.WorkTasks
                        .Count(t => t.WorkTaskStatus.StatusName == "Создано" ||
                                    t.WorkTaskStatus.StatusName == "Назначено");

                    SpecialistsCountTextBlock.Text = specialistsCount.ToString();
                    ActiveSpecialistsCountTextBlock.Text = activeSpecialistsCount.ToString();
                    RoadObjectsCountTextBlock.Text = roadObjectsCount.ToString();
                    WorkTasksCountTextBlock.Text = workTasksCount.ToString();
                    TodayTasksCountTextBlock.Text = todayTasksCount.ToString();
                    InProgressTasksCountTextBlock.Text = inProgressTasksCount.ToString();
                    CompletedTasksCountTextBlock.Text = completedTasksCount.ToString();
                    PlannedTasksCountTextBlock.Text = plannedTasksCount.ToString();

                    var upcomingTasks = db.WorkTasks
                        .Include(t => t.RoadObject)
                        .Include(t => t.WorkTaskStatus)
                        .Include(t => t.WorkTaskSpecialists.Select(x => x.Specialist))
                        .Where(t => t.TaskDate >= today)
                        .OrderBy(t => t.TaskDate)
                        .ThenBy(t => t.StartTime)
                        .Take(10)
                        .ToList();

                    UpcomingTasksDataGrid.ItemsSource = upcomingTasks;
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки данных главной страницы:\n" + ex.Message);
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadDashboardData();
        }
    }
}

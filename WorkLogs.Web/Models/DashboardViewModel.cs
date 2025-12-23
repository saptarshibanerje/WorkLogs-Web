using System;
using System.Collections.Generic;

namespace WorkLogs.Web.Models
{
    public class DashboardViewModel
    {
        public DateTime TodayDate { get; set; }
        public int TotalWorkLogs { get; set; }
        public int TotalSections { get; set; }
        public int TotalItems { get; set; }
        public int ActiveUsers { get; set; }
        
        public int ThisWeekLogs { get; set; }
        
        public int ThisMonthLogs { get; set; }
        
        public int PendingLogs { get; set; }
        
        public List<WorkLogViewModel> RecentWorkLogs { get; set; } = new List<WorkLogViewModel>();
        public List<WorkLogViewModel> RecentLogs { get; set; } = new List<WorkLogViewModel>();
        
        public List<DeadlineViewModel> UpcomingDeadlines { get; set; } = new List<DeadlineViewModel>();
        
        public QuickStatsViewModel QuickStats { get; set; } = new QuickStatsViewModel();
    }

    public class DeadlineViewModel
    {
        public string Title { get; set; }
        public DateTime DueDate { get; set; }
        public string Priority { get; set; }
        public int DaysRemaining { get; set; }
    }

    public class QuickStatsViewModel
    {
        public double AverageLogsPerDay { get; set; }
        public double TotalHoursLogged { get; set; }
        public int ProjectsWorkedOn { get; set; }
        public int CompletedTasks { get; set; }
        public Dictionary<string, int> LogsByProject { get; set; } = new Dictionary<string, int>();
    }
}

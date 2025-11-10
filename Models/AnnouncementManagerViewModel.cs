using System;

namespace MyDashboardApp.Models
{
    public class AnnouncementManagerViewModel
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public bool IsTop { get; set; }
        public bool IsShow { get; set; }
        public Guid? FileGuid { get; set; }
    }
}
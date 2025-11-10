using System;
using System.ComponentModel.DataAnnotations;
using MyDashboardApp.Models;

namespace MyDashboardApp.Models
{
    public class ElectronicSignViewModel
    {
        [Display(Name = "員工編號")]
        public string? EmployeeNo { get; set; }
        
        [Display(Name = "部門")]
        public string? Department { get; set; }
        
        [Display(Name = "員工姓名")]
        public string? EmployeeName { get; set; }
        
        [Required(ErrorMessage = "請選擇打卡類型")]
        [Display(Name = "打卡類型")]
        public ClockInWayType? ClockInWay { get; set; }
        
        public DateTime ClockInDateTime { get; set; } = DateTime.Now;
    }
}
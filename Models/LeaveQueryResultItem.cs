using System;
using System.ComponentModel.DataAnnotations;

namespace MyDashboardApp.Models
{
    public class LeaveQueryResultItem
    {
        public Guid Id { get; set; }
        
        [Display(Name = "假單編號")]
        public string FormNo { get; set; } = string.Empty;
        
        [Display(Name = "員工編號")]
        public string EmployeeNo { get; set; } = string.Empty;
        
        [Display(Name = "員工姓名")]
        public string EmployeeName { get; set; } = string.Empty;
        
        [Display(Name = "部門")]
        public string Department { get; set; } = string.Empty;
        
        [Display(Name = "假別")]
        public string LeaveType { get; set; } = string.Empty;
        
        [Display(Name = "開始日期")]
        public DateTime StartDate { get; set; }
        
        [Display(Name = "結束日期")]
        public DateTime EndDate { get; set; }
        
        [Display(Name = "請假天數")]
        public decimal LeaveDays { get; set; }
        
        [Display(Name = "請假原因")]
        public string Reason { get; set; } = string.Empty;
        
        [Display(Name = "狀態")]
        public string Status { get; set; } = string.Empty;
        
        [Display(Name = "申請日期")]
        public DateTime CreatedDate { get; set; }
        
        [Display(Name = "審核備註")]
        public string? ApprovalNote { get; set; }
    }
}

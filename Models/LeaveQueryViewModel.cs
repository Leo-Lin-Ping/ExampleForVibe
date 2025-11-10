using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MyDashboardApp.Models
{
    public class LeaveQueryViewModel
    {
        // 查詢條件
        [Display(Name = "開始日期")]
        public DateTime? StartDate { get; set; }
        
        [Display(Name = "結束日期")]
        public DateTime? EndDate { get; set; }
        
        [Display(Name = "部門代碼")]
        public string? DepartmentCode { get; set; }
        
        [Display(Name = "員工編號")]
        public string? EmployeeNo { get; set; }
        
        [Display(Name = "假別")]
        public string? LeaveType { get; set; }
        
        [Display(Name = "狀態")]
        public string? Status { get; set; }

        // 查詢結果
        public List<LeaveQueryResultItem> Results { get; set; } = new();
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
    }
}

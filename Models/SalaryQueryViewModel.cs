using System;
using System.Collections.Generic;

namespace MyDashboardApp.Models
{
    public class SalaryQueryViewModel
    {
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? EmployeeNo { get; set; }

        public List<SalaryInfo> Results { get; set; } = new();
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
    }
}
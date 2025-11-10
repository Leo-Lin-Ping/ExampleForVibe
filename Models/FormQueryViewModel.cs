using System.Collections.Generic;

namespace MyDashboardApp.Models
{
    public class FormQueryViewModel
    {
        // 查詢條件
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? DepartmentCode { get; set; }
        public string? EmployeeNo { get; set; }
        public string? FormType { get; set; }
        public string? Status { get; set; }
        public string? AbsentCode { get; set; }

        // 查詢結果
        public List<FormQueryResultItem> Results { get; set; } = new();
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
    }
}
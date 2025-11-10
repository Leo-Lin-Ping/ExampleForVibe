using System;

namespace MyDashboardApp.Models
{
    public class SalaryInfo
    {
        public Guid EmployeeId { get; set; }
        public string? EmployeeNo { get; set; }
        public string? EmployeeName { get; set; }
        public decimal BaseSalary { get; set; }
        public decimal Bonus { get; set; }
        public decimal Tax { get; set; }
        public decimal NetPay => BaseSalary + Bonus - Tax;
        public DateTime SalaryMonth { get; set; }
    }
}
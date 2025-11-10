using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyDashboardApp.Models;

namespace MyDashboardApp.Services
{
    public class SalaryQueryService : ISalaryQueryService
    {
        private static readonly List<SalaryInfo> _salaryData = new()
        {
            new SalaryInfo { EmployeeId = Guid.NewGuid(), EmployeeNo = "E001", EmployeeName = "Alice", BaseSalary = 50000, Bonus = 5000, Tax = 8000, SalaryMonth = new DateTime(2024,12,1) },
            new SalaryInfo { EmployeeId = Guid.NewGuid(), EmployeeNo = "E002", EmployeeName = "Bob", BaseSalary = 48000, Bonus = 3000, Tax = 7500, SalaryMonth = new DateTime(2024,12,1) },
            new SalaryInfo { EmployeeId = Guid.NewGuid(), EmployeeNo = "E003", EmployeeName = "Charlie", BaseSalary = 52000, Bonus = 4000, Tax = 8200, SalaryMonth = new DateTime(2024,12,1) }
        };

        public Task<SalaryQueryViewModel> GetQueryAsync(SalaryQueryViewModel criteria)
        {
            var filtered = _salaryData.AsQueryable();

            if (!string.IsNullOrWhiteSpace(criteria.EmployeeNo))
                filtered = filtered.Where(s => s.EmployeeNo == criteria.EmployeeNo);

            if (criteria.BeginDate.HasValue)
                filtered = filtered.Where(s => s.SalaryMonth >= criteria.BeginDate.Value);

            if (criteria.EndDate.HasValue)
                filtered = filtered.Where(s => s.SalaryMonth <= criteria.EndDate.Value);

            var vm = new SalaryQueryViewModel
            {
                BeginDate = criteria.BeginDate,
                EndDate = criteria.EndDate,
                EmployeeNo = criteria.EmployeeNo,
                Results = filtered.ToList(),
                TotalCount = filtered.Count()
            };
            return Task.FromResult(vm);
        }

        public Task<byte[]> ExportAsync(SalaryQueryViewModel criteria)
        {
            // 簡易 CSV 作為範例
            var csv = "EmployeeNo,EmployeeName,BaseSalary,Bonus,Tax,NetPay,SalaryMonth\n" +
                      string.Join("\n", _salaryData.Select(s =>
                          $"{s.EmployeeNo},{s.EmployeeName},{s.BaseSalary},{s.Bonus},{s.Tax},{s.NetPay},{s.SalaryMonth:yyyy-MM}"));
            return Task.FromResult(System.Text.Encoding.UTF8.GetBytes(csv));
        }

        public Task<byte[]> GeneratePdfAsync(Guid employeeId)
        {
            // 產生簡易 PDF 文字檔 (實際應使用 iTextSharp 等)
            var info = _salaryData.FirstOrDefault(s => s.EmployeeId == employeeId);
            var content = info != null
                ? $"Salary Slip for {info.EmployeeName} ({info.EmployeeNo})\nNet Pay: {info.NetPay}"
                : "No data";
            var bytes = System.Text.Encoding.UTF8.GetBytes(content);
            return Task.FromResult(bytes);
        }

        public Task<SalaryQueryViewModel> GetSummaryAsync(DateTime begin, DateTime end)
        {
            var summary = _salaryData
                .Where(s => s.SalaryMonth >= begin && s.SalaryMonth <= end)
                .ToList();

            var vm = new SalaryQueryViewModel
            {
                BeginDate = begin,
                EndDate = end,
                Results = summary,
                TotalCount = summary.Count
            };
            return Task.FromResult(vm);
        }

        public Task<SalaryQueryViewModel> GetDetailAsync(Guid employeeId)
        {
            var detail = _salaryData.Where(s => s.EmployeeId == employeeId).ToList();
            var vm = new SalaryQueryViewModel
            {
                Results = detail,
                TotalCount = detail.Count
            };
            return Task.FromResult(vm);
        }
    }
}
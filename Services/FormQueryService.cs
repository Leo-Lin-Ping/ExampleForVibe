using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyDashboardApp.Models;

namespace MyDashboardApp.Services
{
    public class FormQueryService : IFormQueryService
    {
        private static readonly List<FormQueryResultItem> _data = new()
        {
            new FormQueryResultItem { Id = Guid.NewGuid(), FormNo = "F001", FormType = "Leave", Status = "Approved", CreatedDate = DateTime.Now.AddDays(-10) },
            new FormQueryResultItem { Id = Guid.NewGuid(), FormNo = "F002", FormType = "Expense", Status = "Pending", CreatedDate = DateTime.Now.AddDays(-5) },
            new FormQueryResultItem { Id = Guid.NewGuid(), FormNo = "F003", FormType = "Leave", Status = "Returned", CreatedDate = DateTime.Now.AddDays(-2) }
        };

        public Task<FormQueryViewModel> GetQueryAsync(FormQueryViewModel criteria)
        {
            var result = new FormQueryViewModel
            {
                StartDate = criteria.StartDate,
                EndDate = criteria.EndDate,
                DepartmentCode = criteria.DepartmentCode,
                EmployeeNo = criteria.EmployeeNo,
                FormType = criteria.FormType,
                Status = criteria.Status,
                AbsentCode = criteria.AbsentCode,
                Results = _data
                    .Where(d =>
                        (!criteria.StartDate.HasValue || d.CreatedDate >= criteria.StartDate) &&
                        (!criteria.EndDate.HasValue || d.CreatedDate <= criteria.EndDate) &&
                        (string.IsNullOrWhiteSpace(criteria.FormType) || d.FormType == criteria.FormType) &&
                        (string.IsNullOrWhiteSpace(criteria.Status) || d.Status == criteria.Status))
                    .ToList(),
                TotalCount = _data.Count
            };
            return Task.FromResult(result);
        }

        public Task<byte[]> ExportAsync(FormQueryViewModel criteria)
        {
            // 產生簡易 CSV 作為範例
            var csv = "Id,FormNo,FormType,Status,CreatedDate\n" +
                      string.Join("\n", _data.Select(d => $"{d.Id},{d.FormNo},{d.FormType},{d.Status},{d.CreatedDate:yyyy-MM-dd}"));
            return Task.FromResult(System.Text.Encoding.UTF8.GetBytes(csv));
        }

        public Task<FormQueryResultItem?> GetDetailAsync(Guid id)
        {
            var item = _data.FirstOrDefault(d => d.Id == id);
            return Task.FromResult(item);
        }

        public Task<bool> ResubmitAsync(Guid id)
        {
            var item = _data.FirstOrDefault(d => d.Id == id);
            if (item == null) return Task.FromResult(false);
            item.Status = "Submitted";
            return Task.FromResult(true);
        }

        public Task<bool> UpdateAsync(FormQueryResultItem item)
        {
            var existing = _data.FirstOrDefault(d => d.Id == item.Id);
            if (existing == null) return Task.FromResult(false);
            existing.FormNo = item.FormNo;
            existing.FormType = item.FormType;
            existing.Status = item.Status;
            existing.CreatedDate = item.CreatedDate;
            return Task.FromResult(true);
        }

        public Task<bool> CancelAsync(Guid id)
        {
            var item = _data.FirstOrDefault(d => d.Id == id);
            if (item == null) return Task.FromResult(false);
            item.Status = "Cancelled";
            return Task.FromResult(true);
        }

        public Task<FormQueryViewModel> GetPagedAsync(int page, int pageSize)
        {
            var skip = (page - 1) * pageSize;
            var paged = _data.Skip(skip).Take(pageSize).ToList();
            var vm = new FormQueryViewModel
            {
                Results = paged,
                Page = page,
                PageSize = pageSize,
                TotalCount = _data.Count
            };
            return Task.FromResult(vm);
        }
    }
}
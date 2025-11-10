using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyDashboardApp.Models;
using MyDashboardApp.Data;

namespace MyDashboardApp.Services
{
    public class LeaveQueryService : ILeaveQueryService
    {
        private readonly AppDbContext _context;

        public LeaveQueryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LeaveQueryViewModel> GetQueryAsync(LeaveQueryViewModel criteria)
        {
            var query = _context.LeaveRecords.AsQueryable();

            if (criteria.StartDate.HasValue)
            {
                query = query.Where(l => l.StartDate >= criteria.StartDate.Value);
            }

            if (criteria.EndDate.HasValue)
            {
                query = query.Where(l => l.EndDate <= criteria.EndDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(criteria.EmployeeNo))
            {
                query = query.Where(l => l.EmployeeNo.Contains(criteria.EmployeeNo));
            }

            if (!string.IsNullOrWhiteSpace(criteria.LeaveType))
            {
                query = query.Where(l => l.LeaveType == criteria.LeaveType);
            }

            if (!string.IsNullOrWhiteSpace(criteria.Status))
            {
                query = query.Where(l => l.Status == criteria.Status);
            }

            var results = await query
                .OrderByDescending(l => l.CreatedDate)
                .Select(l => new LeaveQueryResultItem
                {
                    Id = l.Id,
                    FormNo = l.FormNo,
                    EmployeeNo = l.EmployeeNo,
                    EmployeeName = l.EmployeeName,
                    Department = l.Department,
                    LeaveType = l.LeaveType,
                    StartDate = l.StartDate,
                    EndDate = l.EndDate,
                    LeaveDays = l.LeaveDays,
                    Reason = l.Reason,
                    Status = l.Status,
                    CreatedDate = l.CreatedDate,
                    ApprovalNote = l.ApprovalNote
                })
                .ToListAsync();

            return new LeaveQueryViewModel
            {
                StartDate = criteria.StartDate,
                EndDate = criteria.EndDate,
                EmployeeNo = criteria.EmployeeNo,
                LeaveType = criteria.LeaveType,
                Status = criteria.Status,
                Results = results,
                TotalCount = results.Count
            };
        }

        public async Task<byte[]> ExportAsync(LeaveQueryViewModel criteria)
        {
            var data = await GetQueryAsync(criteria);
            var csv = "假單編號,員工編號,員工姓名,部門,假別,開始日期,結束日期,請假天數,請假原因,狀態,申請日期\n" +
                      string.Join("\n", data.Results.Select(d =>
                          $"{d.FormNo},{d.EmployeeNo},{d.EmployeeName},{d.Department},{d.LeaveType}," +
                          $"{d.StartDate:yyyy-MM-dd},{d.EndDate:yyyy-MM-dd},{d.LeaveDays},{d.Reason},{d.Status},{d.CreatedDate:yyyy-MM-dd}"));
            return System.Text.Encoding.UTF8.GetBytes(csv);
        }

        public async Task<LeaveQueryResultItem?> GetDetailAsync(Guid id)
        {
            var record = await _context.LeaveRecords.FindAsync(id);
            if (record == null) return null;

            return new LeaveQueryResultItem
            {
                Id = record.Id,
                FormNo = record.FormNo,
                EmployeeNo = record.EmployeeNo,
                EmployeeName = record.EmployeeName,
                Department = record.Department,
                LeaveType = record.LeaveType,
                StartDate = record.StartDate,
                EndDate = record.EndDate,
                LeaveDays = record.LeaveDays,
                Reason = record.Reason,
                Status = record.Status,
                CreatedDate = record.CreatedDate,
                ApprovalNote = record.ApprovalNote
            };
        }

        public async Task<bool> ResubmitAsync(Guid id)
        {
            var record = await _context.LeaveRecords.FindAsync(id);
            if (record == null) return false;

            record.Status = "審核中";
            record.UpdatedDate = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(LeaveQueryResultItem item)
        {
            var record = await _context.LeaveRecords.FindAsync(item.Id);
            if (record == null) return false;

            record.LeaveType = item.LeaveType;
            record.StartDate = item.StartDate;
            record.EndDate = item.EndDate;
            record.LeaveDays = item.LeaveDays;
            record.Reason = item.Reason;
            record.UpdatedDate = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CancelAsync(Guid id)
        {
            var record = await _context.LeaveRecords.FindAsync(id);
            if (record == null) return false;

            record.Status = "已取消";
            record.UpdatedDate = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<LeaveQueryViewModel> GetPagedAsync(int page, int pageSize)
        {
            var totalCount = await _context.LeaveRecords.CountAsync();
            var skip = (page - 1) * pageSize;

            var results = await _context.LeaveRecords
                .OrderByDescending(l => l.CreatedDate)
                .Skip(skip)
                .Take(pageSize)
                .Select(l => new LeaveQueryResultItem
                {
                    Id = l.Id,
                    FormNo = l.FormNo,
                    EmployeeNo = l.EmployeeNo,
                    EmployeeName = l.EmployeeName,
                    Department = l.Department,
                    LeaveType = l.LeaveType,
                    StartDate = l.StartDate,
                    EndDate = l.EndDate,
                    LeaveDays = l.LeaveDays,
                    Reason = l.Reason,
                    Status = l.Status,
                    CreatedDate = l.CreatedDate,
                    ApprovalNote = l.ApprovalNote
                })
                .ToListAsync();

            return new LeaveQueryViewModel
            {
                Results = results,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}

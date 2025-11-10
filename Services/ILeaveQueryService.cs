using System;
using System.Threading.Tasks;
using MyDashboardApp.Models;

namespace MyDashboardApp.Services
{
    public interface ILeaveQueryService
    {
        Task<LeaveQueryViewModel> GetQueryAsync(LeaveQueryViewModel criteria);
        Task<byte[]> ExportAsync(LeaveQueryViewModel criteria);
        Task<LeaveQueryResultItem?> GetDetailAsync(Guid id);
        Task<bool> ResubmitAsync(Guid id);
        Task<bool> UpdateAsync(LeaveQueryResultItem item);
        Task<bool> CancelAsync(Guid id);
        Task<LeaveQueryViewModel> GetPagedAsync(int page, int pageSize);
    }
}

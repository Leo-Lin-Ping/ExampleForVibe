using System.Collections.Generic;
using System.Threading.Tasks;
using MyDashboardApp.Models;

namespace MyDashboardApp.Services
{
    public interface IFormQueryService
    {
        Task<FormQueryViewModel> GetQueryAsync(FormQueryViewModel criteria);
        Task<byte[]> ExportAsync(FormQueryViewModel criteria);
        Task<FormQueryResultItem?> GetDetailAsync(Guid id);
        Task<bool> ResubmitAsync(Guid id);
        Task<bool> UpdateAsync(FormQueryResultItem item);
        Task<bool> CancelAsync(Guid id);
        Task<FormQueryViewModel> GetPagedAsync(int page, int pageSize);
    }
}
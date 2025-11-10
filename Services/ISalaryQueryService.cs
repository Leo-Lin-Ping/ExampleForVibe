using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MyDashboardApp.Models;

namespace MyDashboardApp.Services
{
    public interface ISalaryQueryService
    {
        Task<SalaryQueryViewModel> GetQueryAsync(SalaryQueryViewModel criteria);
        Task<byte[]> ExportAsync(SalaryQueryViewModel criteria);
        Task<byte[]> GeneratePdfAsync(Guid employeeId);
        Task<SalaryQueryViewModel> GetSummaryAsync(DateTime begin, DateTime end);
        Task<SalaryQueryViewModel> GetDetailAsync(Guid employeeId);
    }
}
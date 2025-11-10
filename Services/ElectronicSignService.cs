using System;
using System.Threading.Tasks;
using MyDashboardApp.Models;
using MyDashboardApp.Data;

namespace MyDashboardApp.Services
{
    public class ElectronicSignService : IElectronicSignService
    {
        private readonly AppDbContext _context;

        public ElectronicSignService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> SubmitAsync(ElectronicSignViewModel model)
        {
            try
            {
                if (!model.ClockInWay.HasValue)
                {
                    return false;
                }

                var record = new ClockInRecord
                {
                    Id = Guid.NewGuid(),
                    EmployeeNo = model.EmployeeNo ?? "Unknown",
                    EmployeeName = model.EmployeeName ?? "Unknown",
                    Department = model.Department ?? "Unknown",
                    ClockInType = (int)model.ClockInWay.Value,
                    ClockInDateTime = model.ClockInDateTime,
                    CreatedAt = DateTime.Now
                };

                _context.ClockInRecords.Add(record);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}

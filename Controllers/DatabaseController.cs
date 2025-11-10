using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyDashboardApp.Data;
using System.Linq;
using System.Threading.Tasks;

namespace MyDashboardApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DatabaseController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DatabaseController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Database/clockin
        [HttpGet("clockin")]
        public async Task<IActionResult> GetClockInRecords()
        {
            var records = await _context.ClockInRecords
                .OrderByDescending(c => c.ClockInDateTime)
                .Take(100)
                .Select(c => new
                {
                    c.Id,
                    c.EmployeeNo,
                    c.EmployeeName,
                    c.Department,
                    ClockInType = c.ClockInType == 0 ? "上班" : "下班",
                    ClockInDateTime = c.ClockInDateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    CreatedAt = c.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss")
                })
                .ToListAsync();

            return Ok(new
            {
                total = records.Count,
                data = records
            });
        }

        // GET: api/Database/leaves
        [HttpGet("leaves")]
        public async Task<IActionResult> GetLeaveRecords()
        {
            var records = await _context.LeaveRecords
                .OrderByDescending(l => l.CreatedDate)
                .Take(100)
                .Select(l => new
                {
                    l.Id,
                    l.FormNo,
                    l.EmployeeNo,
                    l.EmployeeName,
                    l.Department,
                    l.LeaveType,
                    StartDate = l.StartDate.ToString("yyyy-MM-dd"),
                    EndDate = l.EndDate.ToString("yyyy-MM-dd"),
                    l.LeaveDays,
                    l.Reason,
                    l.Status,
                    CreatedDate = l.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss"),
                    UpdatedDate = l.UpdatedDate.HasValue ? l.UpdatedDate.Value.ToString("yyyy-MM-dd HH:mm:ss") : null
                })
                .ToListAsync();

            return Ok(new
            {
                total = records.Count,
                data = records
            });
        }

        // GET: api/Database/stats
        [HttpGet("stats")]
        public async Task<IActionResult> GetDatabaseStats()
        {
            var clockInCount = await _context.ClockInRecords.CountAsync();
            var leaveCount = await _context.LeaveRecords.CountAsync();

            var leaveByStatus = await _context.LeaveRecords
                .GroupBy(l => l.Status)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            var leaveByType = await _context.LeaveRecords
                .GroupBy(l => l.LeaveType)
                .Select(g => new
                {
                    LeaveType = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();

            return Ok(new
            {
                clockInRecordsCount = clockInCount,
                leaveRecordsCount = leaveCount,
                leaveByStatus,
                leaveByType
            });
        }
    }
}

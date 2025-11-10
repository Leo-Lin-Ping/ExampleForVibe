using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MyDashboardApp.Models;
using MyDashboardApp.Services;

namespace MyDashboardApp.Controllers
{
    public class SalaryQueryController : Controller
    {
        private readonly ISalaryQueryService _service;

        public SalaryQueryController(ISalaryQueryService service)
        {
            _service = service;
        }

        // GET: /SalaryQuery/Index
        public async Task<IActionResult> Index()
        {
            var vm = await _service.GetQueryAsync(new SalaryQueryViewModel());
            return View(vm);
        }

        // POST: /SalaryQuery/Index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SalaryQueryViewModel criteria)
        {
            var vm = await _service.GetQueryAsync(criteria);
            return View(vm);
        }

        // GET: /SalaryQuery/Export
        public async Task<IActionResult> Export(SalaryQueryViewModel criteria)
        {
            var bytes = await _service.ExportAsync(criteria);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "SalaryExport.xlsx");
        }

        // GET: /SalaryQuery/DownloadPdf/{employeeId}
        public async Task<IActionResult> DownloadPdf(Guid employeeId)
        {
            var pdfBytes = await _service.GeneratePdfAsync(employeeId);
            return File(pdfBytes, "application/pdf", "Salary.pdf");
        }

        // GET: /SalaryQuery/Clear
        public IActionResult Clear()
        {
            return RedirectToAction(nameof(Index));
        }

        // GET: /SalaryQuery/SalarySummary
        public async Task<IActionResult> SalarySummary(DateTime begin, DateTime end)
        {
            var vm = await _service.GetSummaryAsync(begin, end);
            return View(vm);
        }

        // GET: /SalaryQuery/PayrollDetail/{employeeId}
        public async Task<IActionResult> PayrollDetail(Guid employeeId)
        {
            var vm = await _service.GetDetailAsync(employeeId);
            return View(vm);
        }

        // GET: /SalaryQuery/Detail/{employeeId}
        public async Task<IActionResult> Detail(Guid employeeId)
        {
            var vm = await _service.GetDetailAsync(employeeId);
            return View(vm);
        }
    }
}
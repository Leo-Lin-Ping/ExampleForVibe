using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MyDashboardApp.Models;
using MyDashboardApp.Services;

namespace MyDashboardApp.Controllers
{
    public class LeaveQueryController : Controller
    {
        private readonly ILeaveQueryService _service;

        public LeaveQueryController(ILeaveQueryService service)
        {
            _service = service;
        }

        // GET: /LeaveQuery/Index
        public async Task<IActionResult> Index()
        {
            var vm = await _service.GetQueryAsync(new LeaveQueryViewModel());
            return View(vm);
        }

        // POST: /LeaveQuery/Index (query)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LeaveQueryViewModel criteria)
        {
            var vm = await _service.GetQueryAsync(criteria);
            return View(vm);
        }

        // GET: /LeaveQuery/Export
        public async Task<IActionResult> Export(LeaveQueryViewModel criteria)
        {
            var bytes = await _service.ExportAsync(criteria);
            return File(bytes, "text/csv", "LeaveQueryExport.csv");
        }

        // GET: /LeaveQuery/Details/{id}
        public async Task<IActionResult> Details(Guid id)
        {
            var item = await _service.GetDetailAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // GET: /LeaveQuery/Print/{id}
        public async Task<IActionResult> Print(Guid id)
        {
            var item = await _service.GetDetailAsync(id);
            if (item == null) return NotFound();
            return View("Print", item);
        }

        // POST: /LeaveQuery/Resubmit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Resubmit(Guid id)
        {
            var success = await _service.ResubmitAsync(id);
            TempData["Message"] = success ? "重新送出成功" : "重新送出失敗";
            return RedirectToAction(nameof(Index));
        }

        // GET: /LeaveQuery/Edit/{id}
        public async Task<IActionResult> Edit(Guid id)
        {
            var item = await _service.GetDetailAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /LeaveQuery/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, LeaveQueryResultItem model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            var success = await _service.UpdateAsync(model);
            TempData["Message"] = success ? "更新成功" : "更新失敗";
            return RedirectToAction(nameof(Index));
        }

        // POST: /LeaveQuery/Cancel/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(Guid id)
        {
            var success = await _service.CancelAsync(id);
            TempData["Message"] = success ? "取消成功" : "取消失敗";
            return RedirectToAction(nameof(Index));
        }
    }
}

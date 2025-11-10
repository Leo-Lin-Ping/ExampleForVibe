using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MyDashboardApp.Models;
using MyDashboardApp.Services;

namespace MyDashboardApp.Controllers
{
    public class FormQueryController : Controller
    {
        private readonly IFormQueryService _service;

        public FormQueryController(IFormQueryService service)
        {
            _service = service;
        }

        // GET: /FormQuery/Index
        public async Task<IActionResult> Index()
        {
            var vm = await _service.GetQueryAsync(new FormQueryViewModel());
            return View(vm);
        }

        // POST: /FormQuery/Index (query)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(FormQueryViewModel criteria)
        {
            var vm = await _service.GetQueryAsync(criteria);
            return View(vm);
        }

        // GET: /FormQuery/Export
        public async Task<IActionResult> Export(FormQueryViewModel criteria)
        {
            var bytes = await _service.ExportAsync(criteria);
            return File(bytes, "text/csv", "FormQueryExport.csv");
        }

        // GET: /FormQuery/Details/{id}
        public async Task<IActionResult> Details(Guid id)
        {
            var item = await _service.GetDetailAsync(id);
            if (item == null) return NotFound();
            return PartialView("GetLeaveDetail", item);
        }

        // GET: /FormQuery/GetSignFlow/{id}
        public async Task<IActionResult> GetSignFlow(Guid id)
        {
            // 假資料示範
            var flow = new { FormId = id, Steps = new[] { "Submit", "Approve", "Complete" } };
            await Task.CompletedTask; // 確保方法為真正的非同步
            return PartialView("GetSignFlow", flow);
        }

        // GET: /FormQuery/Print/{id}
        public async Task<IActionResult> Print(Guid id)
        {
            var item = await _service.GetDetailAsync(id);
            if (item == null) return NotFound();
            return View("Print", item);
        }

        // POST: /FormQuery/Resubmit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Resubmit(Guid id)
        {
            var success = await _service.ResubmitAsync(id);
            TempData["Message"] = success ? "重新送出成功" : "重新送出失敗";
            return RedirectToAction(nameof(Index));
        }

        // GET: /FormQuery/Edit/{id}
        public async Task<IActionResult> Edit(Guid id)
        {
            var item = await _service.GetDetailAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /FormQuery/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, FormQueryResultItem model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            var success = await _service.UpdateAsync(model);
            TempData["Message"] = success ? "更新成功" : "更新失敗";
            return RedirectToAction(nameof(Index));
        }

        // POST: /FormQuery/Cancel/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(Guid id)
        {
            var success = await _service.CancelAsync(id);
            return Json(new { success });
        }

        // GET: /FormQuery/Page/{page}
        public async Task<IActionResult> Page(int page = 1)
        {
            var vm = await _service.GetPagedAsync(page, 10);
            return View("Index", vm);
        }
    }
}
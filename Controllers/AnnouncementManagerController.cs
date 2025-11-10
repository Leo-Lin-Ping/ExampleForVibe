using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MyDashboardApp.Models;
using MyDashboardApp.Services;

namespace MyDashboardApp.Controllers
{
    public class AnnouncementManagerController : Controller
    {
        private readonly IAnnouncementManagerService _service;

        public AnnouncementManagerController(IAnnouncementManagerService service)
        {
            _service = service;
        }

        // GET: /AnnouncementManager/Index
        public async Task<IActionResult> Index()
        {
            var list = await _service.GetAllAsync();
            return View(list);
        }

        // GET: /AnnouncementManager/Deleted
        public async Task<IActionResult> Deleted()
        {
            var list = await _service.GetDeletedAsync();
            return View(list);
        }

        // GET: /AnnouncementManager/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /AnnouncementManager/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AnnouncementManagerViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            await _service.CreateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        // GET: /AnnouncementManager/Edit/{id}
        public async Task<IActionResult> Edit(Guid id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: /AnnouncementManager/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, AnnouncementManagerViewModel model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            await _service.UpdateAsync(model);
            return RedirectToAction(nameof(Index));
        }

        // POST: /AnnouncementManager/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // POST: /AnnouncementManager/ToggleStatus/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(Guid id)
        {
            await _service.ToggleShowHideAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // POST: /AnnouncementManager/SetEndTime/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetEndTime(Guid id, DateTime? endTime)
        {
            await _service.SetEndTimeAsync(id, endTime);
            return RedirectToAction(nameof(Index));
        }

        // POST: /AnnouncementManager/Pin/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pin(Guid id, bool isTop)
        {
            await _service.SetTopAsync(id, isTop);
            return RedirectToAction(nameof(Index));
        }

        // POST: /AnnouncementManager/AttachFile/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AttachFile(Guid id, Guid fileGuid)
        {
            await _service.AttachFileAsync(id, fileGuid);
            return RedirectToAction(nameof(Edit), new { id });
        }
    }
}
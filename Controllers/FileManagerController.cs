using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MyDashboardApp.Models;
using MyDashboardApp.Services;

namespace MyDashboardApp.Controllers
{
    public class FileManagerController : Controller
    {
        private readonly IFileManagerService _service;

        public FileManagerController(IFileManagerService service)
        {
            _service = service;
        }

        // GET: /FileManager/Index
        public async Task<IActionResult> Index()
        {
            var vm = await _service.GetAllAsync();
            return View(vm);
        }

        // GET: /FileManager/Upload
        public IActionResult Upload()
        {
            return View();
        }

        // POST: /FileManager/Upload
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(Guid fileGuid)
        {
            await _service.AddFileAsync(fileGuid);
            return RedirectToAction(nameof(Index));
        }
    }
}
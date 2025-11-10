using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MyDashboardApp.Models;
using MyDashboardApp.Services;

namespace MyDashboardApp.Controllers
{
    public class ElectronicSignController : Controller
    {
        private readonly IElectronicSignService _service;

        public ElectronicSignController(IElectronicSignService service)
        {
            _service = service;
        }

        // GET: /ElectronicSign/Index
        public IActionResult Index()
        {
            // TODO: 從當前登入使用者取得員工資訊
            var model = new ElectronicSignViewModel
            {
                EmployeeNo = "E001", // 示範資料
                Department = "資訊部", // 示範資料
                EmployeeName = "張三" // 示範資料
            };
            return View(model);
        }

        // POST: /ElectronicSign/Index
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ElectronicSignViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _service.SubmitAsync(model);
            TempData["Message"] = result ? "打卡成功" : "打卡失敗";
            return RedirectToAction(nameof(Index));
        }

        // GET: /ElectronicSign/CheckData
        public IActionResult CheckData()
        {
            // 示範檢查資料
            var sample = new { Status = "OK", Time = DateTime.Now };
            return View(sample);
        }
    }
}

using System.Collections.Generic;

namespace MyDashboardApp.Services
{
    public class NavigationService : INavigationService
    {
        public List<NavigationMenuItem> GetMenuItems()
        {
            return new List<NavigationMenuItem>
            {
                new NavigationMenuItem
                {
                    Title = "儀表板",
                    Icon = "bi bi-speedometer2",
                    Controller = "Dashboard",
                    Description = "系統概覽"
                },
                new NavigationMenuItem
                {
                    Title = "電子簽到",
                    Icon = "bi bi-clock",
                    Controller = "ElectronicSign",
                    Description = "員工打卡管理"
                },
                new NavigationMenuItem
                {
                    Title = "假單查詢",
                    Icon = "bi bi-file-earmark-text",
                    Controller = "LeaveQuery",
                    Description = "假單查詢與管理"
                },
                new NavigationMenuItem
                {
                    Title = "公告管理",
                    Icon = "bi bi-megaphone",
                    Controller = "AnnouncementManager",
                    Description = "系統公告管理"
                },
                new NavigationMenuItem
                {
                    Title = "薪資查詢",
                    Icon = "bi bi-cash-stack",
                    Controller = "SalaryQuery",
                    Description = "薪資資訊與報表"
                },
                new NavigationMenuItem
                {
                    Title = "檔案管理",
                    Icon = "bi bi-folder",
                    Controller = "FileManager",
                    Description = "公告附件管理"
                }
            };
        }
    }
}
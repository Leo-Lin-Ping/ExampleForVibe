using System.Collections.Generic;

namespace MyDashboardApp.Services
{
    public class NavigationMenuItem
    {
        public string Title { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Controller { get; set; } = string.Empty;
        public string Action { get; set; } = "Index";
        public string Description { get; set; } = string.Empty;
    }

    public interface INavigationService
    {
        List<NavigationMenuItem> GetMenuItems();
    }
}
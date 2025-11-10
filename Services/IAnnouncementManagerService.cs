using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MyDashboardApp.Models;

namespace MyDashboardApp.Services
{
    public interface IAnnouncementManagerService
    {
        Task<List<AnnouncementManagerViewModel>> GetAllAsync();
        Task<List<AnnouncementManagerViewModel>> GetDeletedAsync();
        Task<AnnouncementManagerViewModel?> GetByIdAsync(Guid id);
        Task CreateAsync(AnnouncementManagerViewModel model);
        Task UpdateAsync(AnnouncementManagerViewModel model);
        Task DeleteAsync(Guid id);
        Task ToggleShowHideAsync(Guid id);
        Task SetEndTimeAsync(Guid id, DateTime? endTime);
        Task SetTopAsync(Guid id, bool isTop);
        Task AttachFileAsync(Guid id, Guid fileGuid);
    }
}
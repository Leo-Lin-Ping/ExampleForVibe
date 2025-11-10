using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyDashboardApp.Models;

namespace MyDashboardApp.Services
{
    public class AnnouncementManagerService : IAnnouncementManagerService
    {
        private static readonly List<AnnouncementManagerViewModel> _announcements = new()
        {
            new AnnouncementManagerViewModel
            {
                Id = Guid.NewGuid(),
                Title = "系統維護通知",
                Content = "系統將於本週六 02:00-04:00 進行維護。",
                StartTime = DateTime.Now,
                IsShow = true,
                IsTop = false
            },
            new AnnouncementManagerViewModel
            {
                Id = Guid.NewGuid(),
                Title = "新功能上線",
                Content = "即日起可使用電子簽到功能。",
                StartTime = DateTime.Now.AddDays(-5),
                IsShow = true,
                IsTop = true
            }
        };

        public Task<List<AnnouncementManagerViewModel>> GetAllAsync()
        {
            var list = _announcements.Where(a => a.IsShow).ToList();
            return Task.FromResult(list);
        }

        public Task<List<AnnouncementManagerViewModel>> GetDeletedAsync()
        {
            var list = _announcements.Where(a => !a.IsShow).ToList();
            return Task.FromResult(list);
        }

        public Task<AnnouncementManagerViewModel?> GetByIdAsync(Guid id)
        {
            var item = _announcements.FirstOrDefault(a => a.Id == id);
            return Task.FromResult(item);
        }

        public Task CreateAsync(AnnouncementManagerViewModel model)
        {
            model.Id = Guid.NewGuid();
            _announcements.Add(model);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(AnnouncementManagerViewModel model)
        {
            var existing = _announcements.FirstOrDefault(a => a.Id == model.Id);
            if (existing != null)
            {
                existing.Title = model.Title;
                existing.Content = model.Content;
                existing.StartTime = model.StartTime;
                existing.EndTime = model.EndTime;
                existing.IsTop = model.IsTop;
                existing.IsShow = model.IsShow;
                existing.FileGuid = model.FileGuid;
            }
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Guid id)
        {
            var item = _announcements.FirstOrDefault(a => a.Id == id);
            if (item != null) _announcements.Remove(item);
            return Task.CompletedTask;
        }

        public Task ToggleShowHideAsync(Guid id)
        {
            var item = _announcements.FirstOrDefault(a => a.Id == id);
            if (item != null) item.IsShow = !item.IsShow;
            return Task.CompletedTask;
        }

        public Task SetEndTimeAsync(Guid id, DateTime? endTime)
        {
            var item = _announcements.FirstOrDefault(a => a.Id == id);
            if (item != null) item.EndTime = endTime;
            return Task.CompletedTask;
        }

        public Task SetTopAsync(Guid id, bool isTop)
        {
            var item = _announcements.FirstOrDefault(a => a.Id == id);
            if (item != null) item.IsTop = isTop;
            return Task.CompletedTask;
        }

        public Task AttachFileAsync(Guid id, Guid fileGuid)
        {
            var item = _announcements.FirstOrDefault(a => a.Id == id);
            if (item != null) item.FileGuid = fileGuid;
            return Task.CompletedTask;
        }
    }
}
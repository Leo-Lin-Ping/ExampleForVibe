using System;
using System.Threading.Tasks;
using MyDashboardApp.Models;

namespace MyDashboardApp.Services
{
    public class FileManagerService : IFileManagerService
    {
        private static readonly FileManagerViewModel _vm = new();

        public Task<FileManagerViewModel> GetAllAsync()
        {
            return Task.FromResult(_vm);
        }

        public Task AddFileAsync(Guid fileGuid)
        {
            if (!_vm.UploadedFileGuids.Contains(fileGuid))
                _vm.UploadedFileGuids.Add(fileGuid);
            return Task.CompletedTask;
        }
    }
}
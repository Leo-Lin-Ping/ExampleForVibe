using System.Threading.Tasks;
using MyDashboardApp.Models;

namespace MyDashboardApp.Services
{
    public interface IFileManagerService
    {
        Task<FileManagerViewModel> GetAllAsync();
        Task AddFileAsync(Guid fileGuid);
    }
}
using System.Threading.Tasks;
using MyDashboardApp.Models;

namespace MyDashboardApp.Services
{
    public interface IElectronicSignService
    {
        Task<bool> SubmitAsync(ElectronicSignViewModel model);
    }
}
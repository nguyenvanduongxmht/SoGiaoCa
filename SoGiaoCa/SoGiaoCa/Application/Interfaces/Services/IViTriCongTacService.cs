using SoGiaoCa.Application.DTOs.ViTriCongTac;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SoGiaoCa.Application.Interfaces.Services
{
    public interface IViTriCongTacService
    {
        Task<List<ViTriCongTacViewModel>> GetActiveAsync();
        Task<ViTriCongTacViewModel?> GetByIdAsync(int id);
        Task<int> SaveAsync(ViTriCongTacFormModel model);
        Task SoftDeleteAsync(int id, int softDeleteStatusCode = 20);
    }
}
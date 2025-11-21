using SoGiaoCa.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SoGiaoCa.Application.Interfaces.Repositories
{
    public interface IViTriCongTacRepository
    {
        Task<List<ViTriCongTac>> GetAllActiveAsync();
        Task<ViTriCongTac?> GetByIdAsync(int id);
        Task<ViTriCongTac> AddAsync(ViTriCongTac entity);
        Task<ViTriCongTac> UpdateAsync(ViTriCongTac entity);

        Task<bool> IsTenViTriUniqueAsync(string tenViTri, int id = 0);
        Task<int> SaveChangesAsync();
    }
}
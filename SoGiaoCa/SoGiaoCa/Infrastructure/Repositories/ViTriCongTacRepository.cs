using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Infrastructure.Data; // Giả định DbContext
using Microsoft.EntityFrameworkCore;

namespace SoGiaoCa.Infrastructure.Persistence.Repositories
{
    public class ViTriCongTacRepository : IViTriCongTacRepository
    {
        private readonly SGCDbContext _context; // Thay thế PlcDbContext bằng DbContext thực tế

        public ViTriCongTacRepository(SGCDbContext context)
        {
            _context = context;
        }

        public async Task<List<ViTriCongTac>> GetAllActiveAsync()
        {
            // Chỉ lấy các bản ghi CHƯA bị xóa mềm
            return await _context.ViTriCongTacs
                .Where(x => !x.IsDeleted)
                .ToListAsync();
        }

        public async Task<ViTriCongTac?> GetByIdAsync(int id)
        {
            // Lấy cả bản ghi đã bị xóa mềm nếu cần Service kiểm tra trạng thái
            return await _context.ViTriCongTacs.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<ViTriCongTac> AddAsync(ViTriCongTac entity)
        {
            await _context.ViTriCongTacs.AddAsync(entity);
            return entity;
        }

        public Task<ViTriCongTac> UpdateAsync(ViTriCongTac entity)
        {
            _context.ViTriCongTacs.Update(entity);
            return Task.FromResult(entity);
        }

        public async Task<bool> IsTenViTriUniqueAsync(string tenViTri, int id = 0)
        {
            return await _context.ViTriCongTacs
                .AnyAsync(x => x.TenViTri.Equals(tenViTri) && x.Id != id && !x.IsDeleted);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
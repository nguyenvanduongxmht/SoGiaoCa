// Project: SoGiaoCa.Application/Services/ViTriCongTacService.cs
using AutoMapper;
using SoGiaoCa.Domain.Entities;
using SoGiaoCa.Application.Interfaces.Repositories;
using SoGiaoCa.Application.DTOs.ViTriCongTac;
using SoGiaoCa.Application.Interfaces.Services;

namespace SoGiaoCa.Application.Services
{
    public class ViTriCongTacService : IViTriCongTacService
    {
        private readonly IViTriCongTacRepository _repository;
        private readonly IMapper _mapper;

        public ViTriCongTacService(IViTriCongTacRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        private int GetCurrentUserId() => 1; // Giả định ID người dùng hiện tại

        public async Task<List<ViTriCongTacViewModel>> GetActiveAsync()
        {
            var entities = await _repository.GetAllActiveAsync();
            var viewModels = _mapper.Map<List<ViTriCongTacViewModel>>(entities);

            // Logic bổ sung TenToChuc (cần phải lấy từ bảng Organization thực tế)
            foreach (var vm in viewModels)
            {
                // Thay thế bằng logic truy vấn Organization hoặc Join thực tế
                vm.TenToChuc = $"Tổ Chức Quản Lý ({vm.ToChucId})";
                vm.TrangThai = vm.IsActive ? "Hoạt động" : "Ngưng hoạt động";
            }

            return viewModels;
        }

        public async Task<ViTriCongTacViewModel?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted) return null;
            var viewModel = _mapper.Map<ViTriCongTacViewModel>(entity);
            viewModel.TenToChuc = $"Tổ Chức Quản Lý ({viewModel.ToChucId})";
            return viewModel;
        }

        public async Task<int> SaveAsync(ViTriCongTacFormModel model)
        {
            if (await _repository.IsTenViTriUniqueAsync(model.TenViTri, model.Id))
            {
                throw new InvalidOperationException($"Tên Vị trí '{model.TenViTri}' đã tồn tại.");
            }

            var currentUserId = GetCurrentUserId();
            ViTriCongTac entity;

            if (model.Id == 0) // Thêm mới
            {
                entity = _mapper.Map<ViTriCongTac>(model);
                entity.CreatedDate = DateTime.Now;
                entity.CreatedBy = currentUserId;
                entity.IsDeleted = false;
                entity.SessionId = Guid.NewGuid();

                entity = await _repository.AddAsync(entity);
            }
            else // Cập nhật
            {
                entity = await _repository.GetByIdAsync(model.Id)
                         ?? throw new KeyNotFoundException($"Vị trí ID {model.Id} không tồn tại.");

                _mapper.Map(model, entity);
            }

            entity.ModifiedDate = DateTime.Now;
            entity.ModifiedBy = currentUserId;

            await _repository.SaveChangesAsync();
            return entity.Id;
        }

        public async Task SoftDeleteAsync(int id, int softDeleteStatusCode = 20)
        {
            var entity = await _repository.GetByIdAsync(id);

            if (entity == null || entity.IsDeleted) return;

            entity.IsDeleted = true;
            entity.ModifiedDate = DateTime.Now;
            entity.ModifiedBy = GetCurrentUserId();

            await _repository.UpdateAsync(entity);
            await _repository.SaveChangesAsync();
        }
    }
}
using AutoMapper;
using SoGiaoCa.Domain.Entities; // Entity gốc
using SoGiaoCa.Application.DTOs.ViTriCongTac; // DTO/ViewModel

namespace SoGiaoCa.Application.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // 1. Entity <-> ViewModel (Đọc)
            CreateMap<ViTriCongTac, ViTriCongTacViewModel>()
                .ForMember(dest => dest.TenToChuc, opt => opt.Ignore())
                .ForMember(dest => dest.TrangThai, opt => opt.Ignore())
                .ReverseMap();

            // 2. FormModel <-> Entity (Ghi)
            CreateMap<ViTriCongTacFormModel, ViTriCongTac>()
                // Bỏ qua các trường metadata BaseEntity để Service tự quản lý
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
                .ForMember(dest => dest.ModifiedDate, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.ModifiedBy, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.SessionId, opt => opt.Ignore())
                .ReverseMap();
        }
    }
}
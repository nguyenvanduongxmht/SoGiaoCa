namespace SoGiaoCa.Domain.Entities
{
    using SoGiaoCa.Domain.Enums;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    // ===================================
    // 1. LỚP CƠ SỞ (BASE ENTITIES)
    // ===================================

    public abstract class BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public Guid SessionId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public bool IsDeleted { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public int CreatedBy { get; set; }
        public int ModifiedBy { get; set; }
        public string? Description { get; set; }
        public void UpdateTimestamp()
        {
            ModifiedDate = DateTime.UtcNow;
        }
        protected BaseEntity()
        {
            CreatedDate = DateTime.UtcNow;
            ModifiedDate = DateTime.UtcNow;
            IsDeleted = false;
            IsActive = true;
        }


    }

    public abstract class BaseSgcEntity : BaseEntity
    {
        // Có thể thêm các thuộc tính chung cho SGCs nếu cần
    }

    // ===================================
    // 2. SCHEMA ORGs (TỔ CHỨC VÀ NHÂN SỰ)
    // ===================================

    // 1. Bảng Tổ chức
    [Table("Organization", Schema = "ORGs")]
    public class Organization : BaseEntity
    {
        [Required(ErrorMessage = "Vui lòng nhập tên tổ chức")]
        [MaxLength(100)]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Vui lòng nhập tên đầy đủ")]
        [MaxLength(200)]
        public string? FullName { get; set; }
        [MaxLength(300)]
        public string? Address { get; set; }
        [MaxLength(20)]
        public string? PhoneNumber { get; set; }
        [MaxLength(20)]
        public string? TaxIdentificationNumber { get; set; }
        [MaxLength(20)]
        public string? Fax { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn ngày bắt đầu")]
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? ParentId { get; set; }
        /// <summary>
        /// = /id cha + /id con/
        /// </summary>
        /// 
        [MaxLength(50)]
        public string? TreeUri { get; set; }

        public int? Level { get; set; }
        public Organization? Parent { get; set; }    // Navigation
        public List<Organization>? Children { get; set; }

    }

    // 2. Bảng Chức danh
    [Table("Title", Schema = "ORGs")]
    public class Title : BaseEntity
    {
        [Required(ErrorMessage = "Vui lòng nhập tên chức danh")]
        [MaxLength(100)]
        public string? Name { get; set; } 
    }

    // 3. Bảng Tổ chức - Chức danh
    [Table("OrganizationTitle", Schema = "ORGs")]
    public class OrganizationTitle : BaseEntity
    {
        [Required(ErrorMessage = "Vui lòng chọn tổ chức")]
        [Column("OrganizationId")]
        public int OrganizationId { get; set; }
        [ForeignKey(nameof(OrganizationId))]
        public Organization? Organization { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn chức danh")]
        public int TitleId { get; set; }
        [ForeignKey(nameof(TitleId))]
        public Title? Title { get; set; }
        public byte? Level { get; set; } = 6;

        [Required(ErrorMessage = "Vui lòng chọn ngày bắt đầu")]
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

    }

    // 4. Bảng Cá nhân (Nhân sự)
    [Table("Person", Schema = "ORGs")]
    public class Person : BaseEntity
    {

        [Required(ErrorMessage = "Vui lòng nhập tên")]
        [MaxLength(10)]
        public string FirstName { get; set; }
        [MaxLength(50)]
        [Required(ErrorMessage = "Vui lòng nhập họ")]
        public string FamilyName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        [MaxLength(20)]
        public string IdNumber { get; set; }
        [MaxLength(100)]
        public string Email { get; set; }
        [MaxLength(20)]
        public string PhoneNumber { get; set; }
        public int? UserId { get; set; }
        // Computed Property
        public string FullName => $"{FamilyName} {FirstName}";
        [Required(ErrorMessage = "Vui lòng chọn giới tính")]
        public Sex Sex { get; set; }
        public int? BirthPlaceId { get; set; }

        // Constructor
        public Person() { }

        // Methods
        public int GetAge()
        {
            var today = DateTime.Today;
            var age = today.Year - DateOfBirth.Value.Year;
            if (DateOfBirth.Value.Date > today.AddYears(-age)) age--;
            return age;
        }

        public override string ToString()
        {
            return $"{FullName} ({Email})";
        }


        // Navigation Properties
        public ICollection<OrganizationTitlePerson> OrganizationTitlePeople { get; set; }
        public ICollection<LichTrucMacDinh> LichTrucMacDinhs { get; set; }
        public ICollection<LichTrucThucTe> LichTrucThucTes { get; set; }
        public ICollection<DuLieuChamCong> DuLieuChamCongs { get; set; }
        public ICollection<DuLieuRavaoCongTy> DuLieuRavaoCongTyThos { get; set; }
        public ICollection<GiaoCa> GiaoCaGiver { get; set; }
        public ICollection<GiaoCa> GiaoCaReceiver { get; set; }
        public ICollection<GiaoViec> GiaoViecGiver { get; set; }
        public ICollection<GiaoViec> GiaoViecReceiver { get; set; }
        public ICollection<PhieuXinNghiPhep> PhieuXinNghiPhepRequests { get; set; }
        public ICollection<PhieuXinNghiPhep> PhieuXinNghiPhepApprovers { get; set; }
        public ICollection<DangKyAnCaChiTiet> DangKyAnCaChiTiets { get; set; }
        public ICollection<DinhMucDocHaiNhanSu> DinhMucDocHaiNhanSus { get; set; }
        public ICollection<LinhDocHai> LinhDocHais { get; set; }
        public ICollection<PersonViTriCongTacVaiTro> PersonViTriCongTacVaiTros { get; set; } // Mới
    }

    public class DataReturn
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }


    // 5. Bảng Quan hệ Chức danh - Cá nhân
    [Table("OrganizationTitlePerson", Schema = "ORGs")]
    public class OrganizationTitlePerson : BaseEntity
    {
        [Required(ErrorMessage = "Vui lòng chọn cá nhân")]
        public int PersonId { get; set; }

        [ForeignKey(nameof(PersonId))]
        public Person? Person { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn tổ chức chức danh")]
        [Column("OrganizationTitleId")]
        public int OrganizationTitleId { get; set; }
        [ForeignKey(nameof(OrganizationTitleId))]
        public OrganizationTitle? OrganizationTitle { get; set; }
        [Required(ErrorMessage = "Vui lòng chọn ngày bắt đầu")]
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

    }

    // ===================================
    // 3. SCHEMA SGCs (SỔ GIAO CA & CHẤM CÔNG)
    // ===================================

    // 6. Bảng Cấu hình Ca
    [Table("CauHinhCa", Schema = "SGCs")]
    public class CauHinhCa : BaseSgcEntity
    {
        [StringLength(50)]
        public string MaCa { get; set; }
        public string TenCa { get; set; }
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan GioKetThuc { get; set; }
        public int ThuTu { get; set; }

        // Navigation Properties
        public ICollection<LichTrucMacDinh> LichTrucMacDinhs { get; set; }
        public ICollection<LichTrucThucTe> LichTrucThucTes { get; set; }
        public ICollection<DuLieuChamCong> DuLieuChamCongs { get; set; }
        public ICollection<DangKyAnCaChiTiet> DangKyAnCaChiTiets { get; set; }
        public ICollection<GiaoCa> GiaoCaGivers { get; set; }
        public ICollection<GiaoCa> GiaoCaReceivers { get; set; }
    }

    // MỚI: Bảng Loại Công
    [Table("LoaiCong", Schema = "SGCs")]
    public class LoaiCong : BaseSgcEntity
    {
        public string Ten { get; set; }
        public double HeSoQuyDoiCong { get; set; }

        // Navigation Properties
        public ICollection<DuLieuChamCong> DuLieuChamCongs { get; set; }
    }

    // MỚI: Bảng Nhân sự - Vị trí Công tác - Vai trò
    [Table("Person_ViTriCongTac_VaiTro", Schema = "SGCs")]
    public class PersonViTriCongTacVaiTro : BaseSgcEntity
    {
        public int PersonId { get; set; } // FK
        public int ViTriCongTacId { get; set; } // FK
        public byte DoUuTien { get; set; }
        [StringLength(50)]
        public string VaiTro { get; set; }
        public byte CapQuanLy { get; set; } = 1;

        // Navigation Properties
        public Person Person { get; set; }
        public ViTriCongTac ViTriCongTac { get; set; }
    }

    // 7. Bảng Vị trí Công tác
    [Table("ViTriCongTac", Schema = "SGCs")]
    public class ViTriCongTac : BaseSgcEntity
    {
        public string TenViTri { get; set; }
        public int ToChucId { get; set; } // FK

        // Navigation Properties
        [ForeignKey("ToChucId")]
        public Organization Organization { get; set; }
        public ICollection<LichTrucMacDinh> LichTrucMacDinhs { get; set; }
        public ICollection<LichTrucThucTe> LichTrucThucTes { get; set; }
        public ICollection<GiaoCa> GiaoCas { get; set; }
        public ICollection<ViTriCongTacNhaAnCa> ViTriCongTacNhaAnCas { get; set; }
        public ICollection<PersonViTriCongTacVaiTro> PersonViTriCongTacVaiTros { get; set; } // Mới
        public ICollection<CongViecChuanHoaViTriCongTac> CongViecChuanHoaViTriCongTacs { get; set; } // Mới
    }

    // 8. Bảng Lịch trực Mặc định
    [Table("LichTrucMacDinh", Schema = "SGCs")]
    public class LichTrucMacDinh : BaseSgcEntity
    {
        public DateTime NgayApDung { get; set; }
        public int MaCaId { get; set; } // FK (Đã sửa từ string MaCa sang int MaCaId)
        public int NhanSuId { get; set; } // FK
        public int ViTriCongTacId { get; set; } // FK
        [StringLength(10)]
        public string MaKipTruc { get; set; } // Thuộc tính này không có trong DBML mới, nhưng giữ lại từ code cũ

        // Navigation Properties
        [ForeignKey("MaCaId")]
        public CauHinhCa CauHinhCa { get; set; }
        [ForeignKey("NhanSuId")]
        public Person NhanSu { get; set; }
        public ViTriCongTac ViTriCongTac { get; set; }
    }

    // 9. Bảng Lịch trực Thực tế
    [Table("LichTrucThucTe", Schema = "SGCs")]
    public class LichTrucThucTe : BaseSgcEntity
    {
        public DateTime NgayTruc { get; set; }
        public int MaCaId { get; set; } // FK (Đã sửa từ string MaCa sang int MaCaId)
        public int NhanSuThucTeId { get; set; } // FK
        public int ViTriCongTacId { get; set; } // FK

        // Navigation Properties
        [ForeignKey("MaCaId")]
        public CauHinhCa CauHinhCa { get; set; }
        [ForeignKey("NhanSuThucTeId")]
        public Person NhanSuThucTe { get; set; }
        [ForeignKey("ViTriCongTacId")]
        public ViTriCongTac ViTriCongTac { get; set; }
    }

    // 10. Bảng Dữ liệu Chấm công
    [Table("DuLieuChamCong", Schema = "SGCs")]
    public class DuLieuChamCong : BaseSgcEntity
    {
        public int NhanSuId { get; set; } // FK
        public DateTime NgayChamCong { get; set; }
        public int? MaCaId { get; set; } // FK (Đã sửa từ string MaCa sang int MaCaId)
        public DateTime? ThoiGianVao { get; set; }
        public DateTime? ThoiGianRa { get; set; }
        public int? LoaiCongId { get; set; } // FK Mới

        // Navigation Properties
        [ForeignKey("MaCaId")]
        public CauHinhCa CauHinhCa { get; set; }
        [ForeignKey("NhanSuId")]
        public Person NhanSu { get; set; }
        [ForeignKey("LoaiCongId")]
        public LoaiCong LoaiCong { get; set; }
    }

    // 11. Bảng Dữ liệu Ra vào Công ty (Thô)
    [Table("DuLieuRavaoCongTy", Schema = "SGCs")]
    public class DuLieuRavaoCongTy : BaseSgcEntity
    {
        public int? CaNhanId { get; set; } // FK
        public DateTime? ThoiGian { get; set; }
        [StringLength(10)]
        public string LoaiRaVao { get; set; }
        public int? ViTriID { get; set; }

        // Navigation Properties
        [ForeignKey("CaNhanId")]
        public Person CaNhan { get; set; }
    }

    // 12. Bảng Giao Ca Chính
    [Table("GiaoCa", Schema = "SGCs")]
    public class GiaoCa : BaseSgcEntity
    {
        public DateTime NgayGiaoCa { get; set; }
        public int CaGiaoId { get; set; } // FK (Đã sửa từ MaCaGiao string sang int CaGiaoId)
        public int CaNhanId { get; set; } // FK (Đã sửa từ MaCaNhan string sang int CaNhanId)
        public int NguoiGiaoId { get; set; } // FK
        public int? NguoiNhanId { get; set; } // FK
        public int ViTriCongTacId { get; set; } // FK
        [StringLength(50)]
        public string TrangThaiGiaoCa { get; set; } = "ChuaNhanCa";
        public DateTime? ThoiGianGiao { get; set; } // Thuộc tính này không có trong DBML mới, nhưng giữ lại từ code cũ

        // Navigation Properties
        [ForeignKey("CaGiaoId")]
        public CauHinhCa CaGiao { get; set; }
        [ForeignKey("CaNhanId")]
        public CauHinhCa CaNhan { get; set; }
        [ForeignKey("NguoiGiaoId")]
        public Person NguoiGiao { get; set; }
        [ForeignKey("NguoiNhanId")]
        public Person NguoiNhan { get; set; }
        public ViTriCongTac ViTriCongTac { get; set; }
        public ICollection<GiaoCaHoatDongTrongCa> GiaoCaHoatDongTrongCas { get; set; }
        public ICollection<LienKetGiaoCaGiaoViec> LienKetGiaoCaGiaoViecs { get; set; }
        public ICollection<GiaoCaVanDeTonDong> GiaoCaVanDeTonDongs { get; set; } // Mới
        public ICollection<LichSuGiaoCa> LichSuGiaoCas { get; set; } // Mới
    }

    // MỚI: Bảng Lịch sử Giao Ca
    [Table("LichSuGiaoCa", Schema = "SGCs")]
    public class LichSuGiaoCa : BaseSgcEntity
    {
        public int GiaoCaId { get; set; } // FK
        public int TrangThaiTiepNhan { get; set; } // 1: tiếp nhận, 0: trả lại
        [StringLength(500)]
        public string GhiChu { get; set; }

        // Navigation Properties
        public GiaoCa GiaoCa { get; set; }
    }

    // 13. Bảng Hoạt động trong Ca
    [Table("GiaoCa_HoatDongTrongCa", Schema = "SGCs")]
    public class GiaoCaHoatDongTrongCa : BaseSgcEntity
    {
        public int GiaoCaId { get; set; } // FK
        public int? CongViecId { get; set; } // FK (Mới)
        [Column(TypeName = "nvarchar(max)")]
        public string NoiDungHoatDong { get; set; }
        public string TyLeHoanThanh { get; set; } // (Mới)

        // Navigation Properties
        public GiaoCa GiaoCa { get; set; }
        public CongViecChuanHoa CongViecChuanHoa { get; set; } // Liên kết đến Công việc chuẩn hóa
    }

    // 14. Bảng Giao Việc
    [Table("GiaoViec", Schema = "SGCs")]
    public class GiaoViec : BaseSgcEntity
    {
        public int NguoiGiaoId { get; set; } // FK
        public int? NguoiThucHienId { get; set; } // FK
        public int? CongViecId { get; set; } // FK Mới: Liên kết đến CongViecChuanHoa_ViTriCongTac
        [Column(TypeName = "nvarchar(max)")]
        public string NoiDungGiaoViec { get; set; }
        public DateTime? ThoiHanHoanThanh { get; set; }
        public double? TyLeHoanThanh { get; set; }
        [StringLength(50)]
        public string TrangThaiXacNhanViec { get; set; } = "ChuaThucHien";
        [StringLength(50)]
        public string TrangThaiGiaoViec { get; set; } = "Đã giao việc";
        public DateTime? GioBatDau { get; set; }
        public DateTime? GioKetThuc { get; set; }

        // Navigation Properties
        [ForeignKey("NguoiGiaoId")]
        public Person NguoiGiao { get; set; }
        [ForeignKey("NguoiThucHienId")]
        public Person NguoiThucHien { get; set; }
        [ForeignKey("CongViecId")]
        public CongViecChuanHoaViTriCongTac CongViecChuanHoaViTriCongTac { get; set; }
        public ICollection<LienKetGiaoCaGiaoViec> LienKetGiaoCaGiaoViecs { get; set; }
        public ICollection<DinhKemGiaoViec> DinhKemGiaoViecs { get; set; } // Mới
    }

    // MỚI: Bảng Công Việc Chuẩn hóa
    [Table("CongViecChuanHoa", Schema = "SGCs")]
    public class CongViecChuanHoa : BaseSgcEntity
    {
        [StringLength(500)]
        public string NoiDung { get; set; }

        // Navigation Properties
        public ICollection<CongViecChuanHoaViTriCongTac> CongViecChuanHoaViTriCongTacs { get; set; }
        public ICollection<GiaoCaHoatDongTrongCa> GiaoCaHoatDongTrongCas { get; set; } // Liên kết ngược
    }

    // MỚI: Bảng Công Việc Chuẩn hóa - Vị trí Công tác
    [Table("CongViecChuanHoa_ViTriCongTac", Schema = "SGCs")]
    public class CongViecChuanHoaViTriCongTac : BaseSgcEntity
    {
        public int? CongViecId { get; set; } // FK
        public int? STT { get; set; }
        public int? ViTriCongTacId { get; set; } // FK
        [StringLength(500)]
        public string NoiDung { get; set; }
        public int ViecMacDinh { get; set; } = 0; // 1: Mặc định cho giao ca, 2: Mặc định cho giao việc

        // Navigation Properties
        public CongViecChuanHoa CongViecChuanHoa { get; set; }
        public ViTriCongTac ViTriCongTac { get; set; }
        public ICollection<GiaoViec> GiaoViecs { get; set; }
        public ICollection<GiaoCaVanDeTonDong> GiaoCaVanDeTonDongs { get; set; }
    }

    // MỚI: Bảng File Đính Kèm
    [Table("FileDinhKem", Schema = "SGCs")]
    public class FileDinhKem : BaseSgcEntity
    {
        [StringLength(500)]
        public string DuongDanFile { get; set; }
        [StringLength(100)]
        public string TenFile { get; set; }
        [StringLength(50)]
        public string LoaiFile { get; set; }

        // Navigation Properties
        public ICollection<DinhKemGiaoViec> DinhKemGiaoViecs { get; set; }
        public ICollection<DinhKemVanDeTonDong> DinhKemVanDeTonDongs { get; set; }
    }

    // MỚI: Bảng Đính Kèm - Giao Việc
    [Table("DinhKem_GiaoViec", Schema = "SGCs")]
    public class DinhKemGiaoViec : BaseSgcEntity
    {
        public int IdFileDinhKem { get; set; } // FK
        public int IdGiaoViec { get; set; } // FK

        // Navigation Properties
        [ForeignKey("IdFileDinhKem")]
        public FileDinhKem FileDinhKem { get; set; }
        [ForeignKey("IdGiaoViec")]
        public GiaoViec GiaoViec { get; set; }
    }

    // 15. Bảng Liên kết Giao ca - Giao việc
    [Table("LienKet_GiaoCa_GiaoViec", Schema = "SGCs")]
    public class LienKetGiaoCaGiaoViec : BaseSgcEntity
    {
        public int GiaoCaId { get; set; } // FK
        public int GiaoViecId { get; set; } // FK

        // Navigation Properties
        public GiaoCa GiaoCa { get; set; }
        public GiaoViec GiaoViec { get; set; }
    }

    // 16. Bảng Vấn đề Tồn đọng (Đã đổi tên)
    [Table("GiaoCa_VanDeTonDong", Schema = "SGCs")]
    public class GiaoCaVanDeTonDong : BaseSgcEntity
    {
        public int GiaoCaId { get; set; } // FK
        public int? CongViecId { get; set; } // FK (Liên kết đến CongViecChuanHoa_ViTriCongTac)
        [StringLength(500)]
        public string NoiDungTonDong { get; set; }
        public int MucDoKhan { get; set; }
        [StringLength(50)]
        public string TrangThaiXuLy { get; set; } = "TonDong";

        // Navigation Properties
        public GiaoCa GiaoCa { get; set; }
        [ForeignKey("CongViecId")]
        public CongViecChuanHoaViTriCongTac CongViecChuanHoaViTriCongTac { get; set; }
        public ICollection<DinhKemVanDeTonDong> DinhKemVanDeTonDongs { get; set; } // Mới
    }

    // MỚI: Bảng Đính Kèm - Vấn đề Tồn đọng
    [Table("DinhKem_VanDeTonDong", Schema = "SGCs")]
    public class DinhKemVanDeTonDong : BaseSgcEntity
    {
        public int IdFileDinhKem { get; set; } // FK
        public int IdVanDeTonDong { get; set; } // FK

        // Navigation Properties
        [ForeignKey("IdFileDinhKem")]
        public FileDinhKem FileDinhKem { get; set; }
        [ForeignKey("IdVanDeTonDong")]
        public GiaoCaVanDeTonDong GiaoCaVanDeTonDong { get; set; }
    }


    // 17. Bảng Phiếu xin Nghỉ phép
    [Table("PhieuXinNghiPhep", Schema = "SGCs")]
    public class PhieuXinNghiPhep : BaseSgcEntity
    {
        public int? NguoiXinNghiId { get; set; } // FK
        public int? NguoiPheDuyetId { get; set; } // FK
        public DateTime? TuNgay { get; set; }
        public DateTime? DenNgay { get; set; }
        [StringLength(300)]
        public string LyDoNghi { get; set; }
        [StringLength(50)]
        public string TrangThai { get; set; }

        // Navigation Properties
        [ForeignKey("NguoiXinNghiId")]
        public Person NguoiXinNghi { get; set; }
        [ForeignKey("NguoiPheDuyetId")]
        public Person NguoiPheDuyet { get; set; }
    }

    // 18. Bảng Nhà ăn Ca
    [Table("NhaAnCa", Schema = "SGCs")]
    public class NhaAnCa : BaseSgcEntity
    {
        public string Ten { get; set; }
        public string DiaDiem { get; set; }
        public int? SoLuongSuatAnToiDa { get; set; }

        // Navigation Properties
        public ICollection<ViTriCongTacNhaAnCa> ViTriCongTacNhaAnCas { get; set; }
        public ICollection<DangKyAnCaChiTiet> DangKyAnCaChiTiets { get; set; }
    }

    // 19. Bảng Vị trí Công tác - Nhà ăn Ca
    [Table("ViTriCongTac_NhaAnCa", Schema = "SGCs")]
    public class ViTriCongTacNhaAnCa : BaseSgcEntity
    {
        public int? ViTriCongTacId { get; set; } // FK
        public int? NhaAnCaId { get; set; } // FK

        // Navigation Properties
        public ViTriCongTac ViTriCongTac { get; set; }
        public NhaAnCa NhaAnCa { get; set; }
    }

    // 20. Bảng Đăng ký Ăn ca Chi tiết
    [Table("DangKyAnCaChiTiet", Schema = "SGCs")]
    public class DangKyAnCaChiTiet : BaseSgcEntity
    {
        public int PersonId { get; set; } // FK
        public int? NhaAnId { get; set; } // FK
        public int MaCa { get; set; } // FK (Đã sửa từ string MaCa sang int MaCaId)
        public DateTime? NgayDangKy { get; set; }
        [Column(TypeName = "decimal(18, 0)")]
        public decimal ChiPhiAnCa { get; set; }
        public int SoSuatAn { get; set; } = 1;

        // Navigation Properties
        public Person Person { get; set; }
        [ForeignKey("NhaAnId")]
        public NhaAnCa NhaAn { get; set; }
        [ForeignKey("MaCa")]
        public CauHinhCa CauHinhCa { get; set; }
    }

    // 21. Bảng Danh mục Vật tư Độc hại
    [Table("DanhMucVatTuDocHai", Schema = "SGCs")]
    public class DanhMucVatTuDocHai : BaseSgcEntity
    {
        [StringLength(50)]
        public string MaVatTu { get; set; }
        [StringLength(100)]
        public string TenVatTu { get; set; }
        public int? DonViTinh { get; set; }
        [Column(TypeName = "decimal(18, 0)")]
        public decimal DonGia { get; set; }

        // Navigation Properties
        public ICollection<ChiTietLinhDocHai> ChiTietLinhDocHais { get; set; }
    }

    // 22. Bảng Định mức Độc hại theo Nhân sự
    [Table("DinhMucDocHai_NhanSu", Schema = "SGCs")]
    public class DinhMucDocHaiNhanSu : BaseSgcEntity
    {
        public int? CaNhanId { get; set; } // FK
        public int? MucHuongDocHai { get; set; }
        [Column(TypeName = "decimal(18, 0)")]
        public decimal? DonGia { get; set; }

        // Navigation Properties
        [ForeignKey("CaNhanId")]
        public Person CaNhan { get; set; }
    }

    // 23. Bảng Lĩnh Độc hại (Phiếu Quyết toán Tổng)
    [Table("LinhDocHai", Schema = "SGCs")]
    public class LinhDocHai : BaseSgcEntity
    {
        [StringLength(7)]
        public string KyTinhLuong { get; set; }
        public int CaNhanId { get; set; } // FK
        public int? MucHuongDocHai { get; set; } // Không có trong DBML mới, nhưng giữ lại từ code cũ
        [Column(TypeName = "decimal(18, 0)")]
        public decimal SoNgayCongDocHaiThucTe { get; set; }
        [Column(TypeName = "decimal(18, 0)")]
        public decimal TongTienDuocHuong { get; set; }
        [Column(TypeName = "decimal(18, 0)")]
        public decimal TongTienHangDaLinh { get; set; }
        [Column(TypeName = "decimal(18, 0)")]
        public decimal TongTienHangConThuaThieu { get; set; }
        [StringLength(50)]
        public string TrangThaiQuyetToan { get; set; }

        // Navigation Properties
        [ForeignKey("CaNhanId")]
        public Person CaNhan { get; set; }
        public ICollection<ChiTietLinhDocHai> ChiTietLinhDocHais { get; set; }
    }

    // 24. Bảng Chi tiết Lĩnh Độc hại
    [Table("ChiTiet_LinhDocHai", Schema = "SGCs")]
    public class ChiTietLinhDocHai : BaseSgcEntity
    {
        public int LinhDocHaiID { get; set; } // FK
        public int VatTuId { get; set; } // FK
        [Column(TypeName = "decimal(18, 0)")]
        public decimal SoLuong { get; set; }
        [Column(TypeName = "decimal(18, 0)")]
        public decimal ThanhTien { get; set; }

        // Navigation Properties
        [ForeignKey("LinhDocHaiID")]
        public LinhDocHai LinhDocHai { get; set; }
        [ForeignKey("VatTuId")]
        public DanhMucVatTuDocHai VatTu { get; set; }
    }
}
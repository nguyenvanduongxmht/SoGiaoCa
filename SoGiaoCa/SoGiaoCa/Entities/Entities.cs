namespace SoGiaoCa.Entities
{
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
        public string Description { get; set; }
    }

    public abstract class BaseSgcEntity : BaseEntity
    {
        // Có thể thêm các thuộc tính chung cho SGCs nếu cần
    }

    // ===================================
    // 2. SCHEMA ORGs (5 ENTITIES)
    // ===================================

    // 1. Bảng Tổ chức
    [Table("Organization", Schema = "ORGs")]
    public class Organization : BaseEntity
    {
        public string Name { get; set; }
        public string FullName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string TaxIdentificationNumber { get; set; }
        public string Fax { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? ParentId { get; set; } // FK
        public string TreeUri { get; set; }
        public int? Level { get; set; }

        // Navigation Properties
        public Organization Parent { get; set; }
        public ICollection<Organization> Children { get; set; }
    }

    // 2. Bảng Chức danh
    [Table("Title", Schema = "ORGs")]
    public class Title : BaseEntity
    {
        public string Name { get; set; }
    }

    // 3. Bảng Tổ chức - Chức danh
    [Table("OrganizationTitle", Schema = "ORGs")]
    public class OrganizationTitle : BaseEntity
    {
        public int OrganizationId { get; set; } // FK
        public int TitleId { get; set; } // FK
        public byte? Level { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Navigation Properties
        public Organization Organization { get; set; }
        public Title Title { get; set; }
        public ICollection<OrganizationTitlePerson> OrganizationTitlePeople { get; set; }
    }

    // 4. Bảng Cá nhân (Nhân sự)
    [Table("Person", Schema = "ORGs")]
    public class Person : BaseEntity
    {
        public string FirstName { get; set; }
        public string FamilyName { get; set; }
        public DateTime DateOfBirth { get; set; }
        [StringLength(20)]
        public string IdNumber { get; set; }
        public string Email { get; set; }
        [StringLength(20)]
        public string PhoneNumber { get; set; }
        public int? UserId { get; set; }
        public byte Sex { get; set; }
        public int? BirthPlaceId { get; set; }

        // Navigation Properties cho các bảng khác tham chiếu
        public ICollection<LichTrucThucTe> LichTrucThucTes { get; set; }
        public ICollection<GiaoCa> GiaoCaGiver { get; set; }
        public ICollection<LinhDocHai> LinhDocHais { get; set; }
    }

    // 5. Bảng Quan hệ Chức danh - Cá nhân
    [Table("OrganizationTitlePerson", Schema = "ORGs")]
    public class OrganizationTitlePerson : BaseEntity
    {
        public int PersonId { get; set; } // FK
        public int OrganizationTitleId { get; set; } // FK
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Navigation Properties
        public Person Person { get; set; }
        public OrganizationTitle OrganizationTitle { get; set; }
    }

    // ===================================
    // 3. SCHEMA SGCs (19 ENTITIES)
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
    }

    // 8. Bảng Lịch trực Mặc định
    [Table("LichTrucMacDinh", Schema = "SGCs")]
    public class LichTrucMacDinh : BaseSgcEntity
    {
        public DateTime NgayApDung { get; set; }
        [StringLength(50)]
        public string MaCa { get; set; } // FK
        public int NhanSuId { get; set; } // FK
        public int ViTriCongTacId { get; set; } // FK
        [StringLength(10)]
        public string MaKipTruc { get; set; }

        // Navigation Properties
        [ForeignKey("MaCa")]
        public CauHinhCa CauHinhCa { get; set; }
        public Person NhanSu { get; set; }
        public ViTriCongTac ViTriCongTac { get; set; }
    }

    // 9. Bảng Lịch trực Thực tế
    [Table("LichTrucThucTe", Schema = "SGCs")]
    public class LichTrucThucTe : BaseSgcEntity
    {
        public DateTime NgayTruc { get; set; }
        [StringLength(50)]
        public string MaCa { get; set; } // FK
        public int NhanSuThucTeId { get; set; } // FK
        public int ViTriCongTacId { get; set; } // FK

        // Navigation Properties
        [ForeignKey("MaCa")]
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
        [StringLength(50)]
        public string MaCa { get; set; } // FK
        public DateTime? ThoiGianVao { get; set; }
        public DateTime? ThoiGianRa { get; set; }
        public int? ViTriChamCongId { get; set; }
        public int? DangKyAnCa { get; set; }

        // Navigation Properties
        [ForeignKey("MaCa")]
        public CauHinhCa CauHinhCa { get; set; }
        public Person NhanSu { get; set; }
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
        [StringLength(50)]
        public string MaCaGiao { get; set; } // FK
        [StringLength(50)]
        public string MaCaNhan { get; set; } // FK
        public int NguoiGiaoId { get; set; } // FK
        public int? NguoiNhanId { get; set; } // FK
        public int ViTriCongTacId { get; set; } // FK
        public string TrangThaiGiaoCa { get; set; }
        public DateTime? ThoiGianGiao { get; set; }

        // Navigation Properties
        public ViTriCongTac ViTriCongTac { get; set; }
    }

    // 13. Bảng Hoạt động trong Ca
    [Table("GiaoCa_HoatDongTrongCa", Schema = "SGCs")]
    public class GiaoCaHoatDongTrongCa : BaseSgcEntity
    {
        public int GiaoCaId { get; set; } // FK
        public string NoiDungHoatDong { get; set; }

        // Navigation Properties
        public GiaoCa GiaoCa { get; set; }
    }

    // 14. Bảng Giao Việc
    [Table("GiaoViec", Schema = "SGCs")]
    public class GiaoViec : BaseSgcEntity
    {
        public int NguoiGiaoId { get; set; } // FK
        public int? NguoiThucHienId { get; set; } // FK
        public string NoiDungGiaoViec { get; set; }
        public string TrangThaiViec { get; set; }
        public string KetQuaThucHien { get; set; }

        // Navigation Properties
        [ForeignKey("NguoiGiaoId")]
        public Person NguoiGiao { get; set; }
        [ForeignKey("NguoiThucHienId")]
        public Person NguoiThucHien { get; set; }
    }

    // 15. Bảng Liên kết Giao ca - Giao việc
    [Table("LienKet_GiaoCa_GiaoViec", Schema = "SGCs")]
    public class LienKetGiaoCaGiaoViec : BaseSgcEntity
    {
        [Column("giao_ca_id")]
        public int GiaoCaId { get; set; } // FK
        [Column("giao_viec_id")]
        public int GiaoViecId { get; set; } // FK

        // Navigation Properties
        public GiaoCa GiaoCa { get; set; }
        public GiaoViec GiaoViec { get; set; }
    }

    // 16. Bảng Vấn đề Tồn đọng
    [Table("VanDeTonDong", Schema = "SGCs")]
    public class VanDeTonDong : BaseSgcEntity
    {
        public int GiaoCaId { get; set; } // FK
        public string TieuDe { get; set; }
        public string MoTaChiTiet { get; set; }
        public string MucDoQuanTrong { get; set; }
        public string TrangThaiXuLy { get; set; }

        // Navigation Properties
        public GiaoCa GiaoCa { get; set; }
    }

    // 17. Bảng Phiếu xin Nghỉ phép
    [Table("PhieuXinNghiPhep", Schema = "SGCs")]
    public class PhieuXinNghiPhep : BaseSgcEntity
    {
        public int? NguoiXinNghiId { get; set; } // FK
        public int? NguoiPheDuyetId { get; set; } // FK
        public DateTime? TuNgay { get; set; }
        public DateTime? DenNgay { get; set; }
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
        [StringLength(50)]
        public string MaCa { get; set; }
        public DateTime? NgayDangKy { get; set; }
        [Column(TypeName = "decimal(18, 0)")]
        public decimal ChiPhiAnCa { get; set; }
        public int SoSuatAn { get; set; } = 1;

        // Navigation Properties
        public Person Person { get; set; }
        public NhaAnCa NhaAn { get; set; }
    }

    // 21. Bảng Danh mục Vật tư Độc hại
    [Table("DanhMucVatTuDocHai", Schema = "SGCs")]
    public class DanhMucVatTuDocHai : BaseSgcEntity
    {
        [StringLength(50)]
        public string MaVatTu { get; set; }
        public string TenVatTu { get; set; }
        public int? DonViTinh { get; set; }
        [Column(TypeName = "decimal(18, 0)")]
        public decimal DonGia { get; set; }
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
        public int? MucHuongDocHai { get; set; }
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
        public decimal DonGia { get; set; }
        [Column(TypeName = "decimal(18, 0)")]
        public decimal SoLuong { get; set; }
        [Column(TypeName = "decimal(18, 0)")]
        public decimal ThanhTien { get; set; }

        // Navigation Properties
        public LinhDocHai LinhDocHai { get; set; }
        public DanhMucVatTuDocHai VatTu { get; set; }
    }
}

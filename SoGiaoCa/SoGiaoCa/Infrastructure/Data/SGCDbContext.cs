using Microsoft.EntityFrameworkCore;
using SoGiaoCa.Domain.Entities;

namespace SoGiaoCa.Infrastructure.Data
{
    public class SGCDbContext : DbContext
    {// Cần có constructor này để truyền chuỗi kết nối (hoặc các options)
        public SGCDbContext(DbContextOptions<SGCDbContext> options)
            : base(options)
        {
        }

        // ===================================
        // ORGs SCHEMA SETS
        // ===================================
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<Title> Titles { get; set; }
        public DbSet<OrganizationTitle> OrganizationTitles { get; set; }
        public DbSet<Person> People { get; set; }
        public DbSet<OrganizationTitlePerson> OrganizationTitlePeople { get; set; }

        // ===================================
        // SGCs SCHEMA SETS
        // ===================================
        public DbSet<CauHinhCa> CauHinhCas { get; set; }
        public DbSet<LoaiCong> LoaiCongs { get; set; }
        public DbSet<PersonViTriCongTacVaiTro> PersonViTriCongTacVaiTros { get; set; }
        public DbSet<ViTriCongTac> ViTriCongTacs { get; set; }
        public DbSet<LichTrucMacDinh> LichTrucMacDinhs { get; set; }
        public DbSet<LichTrucThucTe> LichTrucThucTes { get; set; }
        public DbSet<DuLieuChamCong> DuLieuChamCongs { get; set; }
        public DbSet<DuLieuRavaoCongTy> DuLieuRavaoCongTys { get; set; }
        public DbSet<GiaoCa> GiaoCas { get; set; }
        public DbSet<LichSuGiaoCa> LichSuGiaoCas { get; set; }
        public DbSet<GiaoCaHoatDongTrongCa> GiaoCaHoatDongTrongCas { get; set; }
        public DbSet<GiaoViec> GiaoViecs { get; set; }
        public DbSet<CongViecChuanHoa> CongViecChuanHoas { get; set; }
        public DbSet<CongViecChuanHoaViTriCongTac> CongViecChuanHoaViTriCongTacs { get; set; }
        public DbSet<FileDinhKem> FileDinhKems { get; set; }
        public DbSet<DinhKemGiaoViec> DinhKemGiaoViecs { get; set; }
        public DbSet<LienKetGiaoCaGiaoViec> LienKetGiaoCaGiaoViecs { get; set; }
        public DbSet<GiaoCaVanDeTonDong> GiaoCaVanDeTonDongs { get; set; }
        public DbSet<DinhKemVanDeTonDong> DinhKemVanDeTonDongs { get; set; }
        public DbSet<PhieuXinNghiPhep> PhieuXinNghiPheps { get; set; }
        public DbSet<NhaAnCa> NhaAnCas { get; set; }
        public DbSet<ViTriCongTacNhaAnCa> ViTriCongTacNhaAnCas { get; set; }
        public DbSet<DangKyAnCaChiTiet> DangKyAnCaChiTiets { get; set; }
        public DbSet<DanhMucVatTuDocHai> DanhMucVatTuDocHais { get; set; }
        public DbSet<DinhMucDocHaiNhanSu> DinhMucDocHaiNhanSus { get; set; }
        public DbSet<LinhDocHai> LinhDocHais { get; set; }
        public DbSet<ChiTietLinhDocHai> ChiTietLinhDocHais { get; set; }

        // Dùng để cấu hình quan hệ phức tạp, khóa ngoại và khóa chính
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Cấu hình Quan hệ Cha-Con đệ quy cho Organization
            modelBuilder.Entity<Organization>()
                .HasOne(o => o.Parent)
                .WithMany(o => o.Children)
                .HasForeignKey(o => o.ParentId)
                .IsRequired(false);

            // 2. Cấu hình FK tự tham chiếu trong GiaoCa (NguoiGiaoId và NguoiNhanId)
            modelBuilder.Entity<GiaoCa>()
                .HasOne(gc => gc.NguoiGiao)
                .WithMany(p => p.GiaoCaGiver)
                .HasForeignKey(gc => gc.NguoiGiaoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<GiaoCa>()
                .HasOne(gc => gc.NguoiNhan)
                .WithMany(p => p.GiaoCaReceiver)
                .HasForeignKey(gc => gc.NguoiNhanId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // 3. Cấu hình FK tự tham chiếu trong GiaoViec (NguoiGiaoId và NguoiThucHienId)
            modelBuilder.Entity<GiaoViec>()
                .HasOne(gv => gv.NguoiGiao)
                .WithMany(p => p.GiaoViecGiver)
                .HasForeignKey(gv => gv.NguoiGiaoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<GiaoViec>()
                .HasOne(gv => gv.NguoiThucHien)
                .WithMany(p => p.GiaoViecReceiver)
                .HasForeignKey(gv => gv.NguoiThucHienId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // 4. Định nghĩa Khóa chính kép cho các bảng liên kết (nếu chưa dùng BaseEntity.Id)
            // Ví dụ: OrganizationTitlePerson đã có Id từ BaseEntity, nên không cần cấu hình thêm.

            // 5. Cấu hình quan hệ GiaoCa - CauHinhCa
            modelBuilder.Entity<GiaoCa>()
                .HasOne(gc => gc.CaGiao)
                .WithMany(cc => cc.GiaoCaGivers)
                .HasForeignKey(gc => gc.CaGiaoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<GiaoCa>()
                .HasOne(gc => gc.CaNhan)
                .WithMany(cc => cc.GiaoCaReceivers)
                .HasForeignKey(gc => gc.CaNhanId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PhieuXinNghiPhep>()
                .HasOne(pnp => pnp.NguoiXinNghi)
                .WithMany(p => p.PhieuXinNghiPhepRequests) // Ánh xạ ngược về Requests
                .HasForeignKey(pnp => pnp.NguoiXinNghiId)
                .IsRequired(false) // Dựa trên thuộc tính ? của FK (int?)
                .OnDelete(DeleteBehavior.Restrict); // Hoặc DeleteBehavior.NoAction

            modelBuilder.Entity<PhieuXinNghiPhep>()
                .HasOne(pnp => pnp.NguoiPheDuyet)
                .WithMany(p => p.PhieuXinNghiPhepApprovers) // Ánh xạ ngược về Approvers
                .HasForeignKey(pnp => pnp.NguoiPheDuyetId)
                .IsRequired(false) // Dựa trên thuộc tính ? của FK (int?)
                .OnDelete(DeleteBehavior.Restrict); // Hoặc DeleteBehavior.NoAction

            // ... (Giữ nguyên các cấu hình cũ)
        }
    }
}

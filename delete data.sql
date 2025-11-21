-- ******************************************************************
-- PHẦN 1: XÓA DỮ LIỆU BẰNG DELETE FROM (THEO THỨ TỰ PHỤ THUỘC)
-- ******************************************************************

-- 1. Bảng chi tiết cấp cuối cùng
DELETE FROM SGCs.ChiTiet_LinhDocHai;
DELETE FROM SGCs.GiaoCa_HoatDongTrongCa;
DELETE FROM SGCs.GiaoCa_VanDeTonDong;
DELETE FROM SGCs.LienKet_GiaoCa_GiaoViec;
DELETE FROM ORGs.OrganizationTitlePerson;

-- 2. Bảng giao dịch phụ thuộc cấp trung
DELETE FROM SGCs.DangKyAnCaChiTiet;
DELETE FROM SGCs.ViTriCongTac_NhaAnCa;
DELETE FROM SGCs.LichTrucThucTe;
DELETE FROM SGCs.LichTrucMacDinh;
DELETE FROM SGCs.DuLieuChamCong;
DELETE FROM SGCs.GiaoCa; -- Sẽ thành công vì các bảng con đã bị xóa
DELETE FROM SGCs.GiaoViec;
DELETE FROM SGCs.PhieuXinNghiPhep;
DELETE FROM SGCs.DuLieuRavaoCongTy;
DELETE FROM SGCs.LinhDocHai;
DELETE FROM SGCs.DinhMucDocHai_NhanSu;

-- 3. Bảng từ điển/cấu hình cấp trung
DELETE FROM SGCs.CongViecChuanHoa;
DELETE FROM ORGs.OrganizationTitle;
DELETE FROM SGCs.ViTriCongTac;

-- 4. Bảng từ điển/gốc (Không phụ thuộc ai)
DELETE FROM ORGs.Organization; -- Bảng này có quan hệ đệ quy, phải xóa sau OrganizationTitle và ViTriCongTac
DELETE FROM ORGs.Person;
DELETE FROM ORGs.Title;
DELETE FROM SGCs.CauHinhCa;
DELETE FROM SGCs.LoaiCong;
DELETE FROM SGCs.NhaAnCa;
DELETE FROM SGCs.DanhMucVatTuDocHai;


-- ******************************************************************
-- PHẦN 2: ĐẶT LẠI BỘ ĐẾM IDENTITY VỀ 1
-- DBCC CHECKIDENT ('[Schema].[Table]', RESEED, 0)
-- 0 có nghĩa là bản ghi tiếp theo sẽ bắt đầu với ID = 1
-- ******************************************************************

-- ORGs
DBCC CHECKIDENT ('ORGs.Title', RESEED, 0);
DBCC CHECKIDENT ('ORGs.Organization', RESEED, 0);
DBCC CHECKIDENT ('ORGs.OrganizationTitle', RESEED, 0);
DBCC CHECKIDENT ('ORGs.Person', RESEED, 0);
DBCC CHECKIDENT ('ORGs.OrganizationTitlePerson', RESEED, 0);

-- SGCs (Từ điển)
DBCC CHECKIDENT ('SGCs.CauHinhCa', RESEED, 0);
DBCC CHECKIDENT ('SGCs.LoaiCong', RESEED, 0);
DBCC CHECKIDENT ('SGCs.NhaAnCa', RESEED, 0);
DBCC CHECKIDENT ('SGCs.DanhMucVatTuDocHai', RESEED, 0);

-- SGCs (Cấu hình và Giao dịch)
DBCC CHECKIDENT ('SGCs.ViTriCongTac', RESEED, 0);
DBCC CHECKIDENT ('SGCs.CongViecChuanHoa', RESEED, 0);
DBCC CHECKIDENT ('SGCs.LichTrucMacDinh', RESEED, 0);
DBCC CHECKIDENT ('SGCs.LichTrucThucTe', RESEED, 0);
DBCC CHECKIDENT ('SGCs.DuLieuChamCong', RESEED, 0);
DBCC CHECKIDENT ('SGCs.GiaoCa', RESEED, 0);
DBCC CHECKIDENT ('SGCs.GiaoCa_HoatDongTrongCa', RESEED, 0);
DBCC CHECKIDENT ('SGCs.GiaoCa_VanDeTonDong', RESEED, 0);
DBCC CHECKIDENT ('SGCs.GiaoViec', RESEED, 0);
DBCC CHECKIDENT ('SGCs.LienKet_GiaoCa_GiaoViec', RESEED, 0);
DBCC CHECKIDENT ('SGCs.PhieuXinNghiPhep', RESEED, 0);
DBCC CHECKIDENT ('SGCs.DuLieuRavaoCongTy', RESEED, 0);
DBCC CHECKIDENT ('SGCs.ViTriCongTac_NhaAnCa', RESEED, 0);
DBCC CHECKIDENT ('SGCs.DangKyAnCaChiTiet', RESEED, 0);
DBCC CHECKIDENT ('SGCs.DinhMucDocHai_NhanSu', RESEED, 0);
DBCC CHECKIDENT ('SGCs.LinhDocHai', RESEED, 0);
DBCC CHECKIDENT ('SGCs.ChiTiet_LinhDocHai', RESEED, 0);

SELECT N'Đã hoàn tất việc xóa dữ liệu test bằng DELETE FROM và đặt lại bộ đếm Identity về 1 bằng DBCC CHECKIDENT.' AS StatusMessage;
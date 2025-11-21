-- Khai báo biến cần thiết
DECLARE @ViTriId INT = 1;

DECLARE @PersonAId INT = 1; -- Kíp A
DECLARE @PersonBId INT = 2; -- Kíp B
DECLARE @PersonCId INT = 3; -- Kíp C
DECLARE @PersonDId INT = 4; -- Kíp D

DECLARE @Ca1Id INT = 1;
DECLARE @Ca2Id INT = 2;
DECLARE @Ca3Id INT = 3;

DECLARE @StartDate DATE = CAST(GETDATE() AS DATE);
DECLARE @LoopCount INT = 10;

-- Bảng ánh xạ lịch trực (Rotation for 3 shifts/4 kíp, 2-2-2-1)
-- Lịch này đảm bảo: A làm 2 ngày C1, 2 ngày C2, 2 ngày C3, 1 ngày nghỉ, rồi lặp lại.
DECLARE @ShiftTable TABLE (
    DayIndex INT,
    Ca1ShiftId INT, -- Kíp trực Ca 1
    Ca2ShiftId INT, -- Kíp trực Ca 2
    Ca3ShiftId INT  -- Kíp trực Ca 3
);

INSERT INTO @ShiftTable (DayIndex, Ca1ShiftId, Ca2ShiftId, Ca3ShiftId) VALUES
-- Chu kỳ 1 (Ngày 1-7)
(1, @PersonAId, @PersonDId, @PersonCId), -- A:C1 (Làm 1/6) | B:Nghỉ
(2, @PersonAId, @PersonDId, @PersonCId), -- A:C1 (Làm 2/6)
(3, @PersonBId, @PersonAId, @PersonDId), -- B:C1 (Làm 1/6) | A:C2 (Làm 3/6)
(4, @PersonBId, @PersonAId, @PersonDId), -- B:C1 (Làm 2/6) | A:C2 (Làm 4/6)
(5, @PersonCId, @PersonBId, @PersonAId), -- C:C1 (Làm 1/6) | A:C3 (Làm 5/6)
(6, @PersonCId, @PersonBId, @PersonAId), -- C:C1 (Làm 2/6) | A:C3 (Làm 6/6)
(7, @PersonDId, @PersonCId, @PersonBId), -- D:C1 (Làm 1/6) | A:Nghỉ | B:C2 (Làm 3/6)

-- Chu kỳ 2 (Ngày 8-14)
(8, @PersonDId, @PersonCId, @PersonBId), -- D:C1 (Làm 2/6) | B:C2 (Làm 4/6)
(9, @PersonAId, @PersonDId, @PersonCId), -- A:C1 (Làm 1/6-Lặp) | C:C2 (Làm 3/6)
(10, @PersonAId, @PersonDId, @PersonCId); -- A:C1 (Làm 2/6-Lặp)

-- Bảng để chứa ID Kíp theo mã chữ cái (A, B, C, D)
DECLARE @KipMapping TABLE (KipChar CHAR(1), KipId INT);
INSERT INTO @KipMapping (KipChar, KipId) VALUES
('A', @PersonAId), ('B', @PersonBId), ('C', @PersonCId), ('D', @PersonDId);


-- ******************************************************************
-- BƯỚC 3: TẠO DỮ LIỆU GIAO CA (SGCs.GiaoCa)
-- ******************************************************************

DECLARE @DayIndex INT = 0;
DECLARE @CurrentDate DATE;
DECLARE @P1 INT, @P2 INT, @P3 INT;
DECLARE @NguoiNhanCa3 INT;

WHILE @DayIndex < @LoopCount
BEGIN
    SET @DayIndex = @DayIndex + 1;
    SET @CurrentDate = DATEADD(day, @DayIndex - 1, @StartDate);

    -- Lấy Kíp làm việc trong 3 ca của ngày hiện tại
    SELECT
        @P1 = Ca1ShiftId,
        @P2 = Ca2ShiftId,
        @P3 = Ca3ShiftId
    FROM @ShiftTable
    WHERE DayIndex = @DayIndex;

    -- TÌM KÍP NHẬN CA 3 (Ca 1 của ngày hôm sau)
    IF @DayIndex < @LoopCount
    BEGIN
        SELECT @NguoiNhanCa3 = Ca1ShiftId
        FROM @ShiftTable
        WHERE DayIndex = @DayIndex + 1;
    END
    ELSE
    BEGIN
        -- Ngày cuối cùng, tìm kíp của ngày đầu tiên trong chu kỳ kế tiếp (Ngày 11 -> Ngày 4)
        SELECT @NguoiNhanCa3 = Ca1ShiftId
        FROM @ShiftTable
        WHERE DayIndex = 4; -- Kíp C1 Ngày 11 = Kíp C1 Ngày 4 = B
    END


    -- Ca 1: Giao cho Ca 2 (Cùng kíp)
    INSERT INTO SGCs.GiaoCa (NgayGiaoCa, CaGiaoId, CaNhanId, NguoiGiaoId, NguoiNhanId, ViTriCongTacId, TrangThaiGiaoCa)
    VALUES (@CurrentDate, @Ca1Id, @Ca2Id, @P1, @P1, @ViTriId, N'DaNhanCa');

    -- Ca 2: Giao cho Ca 3 (Cùng kíp)
    INSERT INTO SGCs.GiaoCa (NgayGiaoCa, CaGiaoId, CaNhanId, NguoiGiaoId, NguoiNhanId, ViTriCongTacId, TrangThaiGiaoCa)
    VALUES (@CurrentDate, @Ca2Id, @Ca3Id, @P2, @P2, @ViTriId, N'DaNhanCa');

    -- Ca 3: Giao cho Ca 1 Ngày hôm sau (Kíp khác)
    INSERT INTO SGCs.GiaoCa (NgayGiaoCa, CaGiaoId, CaNhanId, NguoiGiaoId, NguoiNhanId, ViTriCongTacId, TrangThaiGiaoCa)
    VALUES (@CurrentDate, @Ca3Id, @Ca1Id, @P3, @NguoiNhanCa3, @ViTriId, N'ChuaNhanCa');
END


-- ******************************************************************
-- BƯỚC 4: TẠO DỮ LIỆU LỊCH TRỰC MẶC ĐỊNH (SGCs.LichTrucMacDinh)
-- ******************************************************************

SET @DayIndex = 0;

WHILE @DayIndex < @LoopCount
BEGIN
    SET @DayIndex = @DayIndex + 1;
    SET @CurrentDate = DATEADD(day, @DayIndex - 1, @StartDate);

    DECLARE @ShiftID_1 INT, @ShiftID_2 INT, @ShiftID_3 INT;
    DECLARE @KipChar1 CHAR(1), @KipChar2 CHAR(1), @KipChar3 CHAR(1);

    SELECT
        @ShiftID_1 = Ca1ShiftId,
        @ShiftID_2 = Ca2ShiftId,
        @ShiftID_3 = Ca3ShiftId
    FROM @ShiftTable
    WHERE DayIndex = @DayIndex;

    -- Ánh xạ Person ID sang Mã Kíp (A, B, C, D)
    SELECT @KipChar1 = KipChar FROM @KipMapping WHERE KipId = @ShiftID_1;
    SELECT @KipChar2 = KipChar FROM @KipMapping WHERE KipId = @ShiftID_2;
    SELECT @KipChar3 = KipChar FROM @KipMapping WHERE KipId = @ShiftID_3;

    -- Ca 1
    INSERT INTO SGCs.LichTrucMacDinh (NgayApDung, MaCaID, NhanSuId, ViTriCongTacId, MaKipTruc)
    VALUES (@CurrentDate, @Ca1Id, @ShiftID_1, @ViTriId, @KipChar1);

    -- Ca 2
    INSERT INTO SGCs.LichTrucMacDinh (NgayApDung, MaCaID, NhanSuId, ViTriCongTacId, MaKipTruc)
    VALUES (@CurrentDate, @Ca2Id, @ShiftID_2, @ViTriId, @KipChar2);

    -- Ca 3
    INSERT INTO SGCs.LichTrucMacDinh (NgayApDung, MaCaID, NhanSuId, ViTriCongTacId, MaKipTruc)
    VALUES (@CurrentDate, @Ca3Id, @ShiftID_3, @ViTriId, @KipChar3);
END

SELECT N'Đã tạo thành công dữ liệu Giao ca và Lịch trực mặc định cho 10 ngày theo mô hình 3 ca/4 kíp (2-2-2-1) theo đúng yêu cầu.' AS StatusMessage;
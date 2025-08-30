CREATE DATABASE QLBanHangWeb
GO
USE QLBanHangWeb
GO

CREATE TABLE NguoiDung
(
UserID INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
FullName NVARCHAR(200) NOT NULL,
Ngaysinh Date NOT NULL,
GioiTinh Bit Not Null,
Anh NVARCHAR(Max),
Diachi NVARCHAR(500),
Phone NVARCHAR(20) NOT NULL,
Email NVARCHAR(200) NOT NULL,
Password varchar(255) NOT NULL
)
GO

CREATE TABLE SanPham
(
IDSanPham INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
PhanLoai NVARCHAR(500) NOT NULL,
TenSP NVARCHAR(500) NOT NULL,
NhaSX NVARCHAR(200) NOT NULL,
Anh NVARCHAR(MAX) NOT NULL,
GiaBan DECIMAL(18,2) NOT NULL,
TonKho INT Not Null,
Mota NVARCHAR(MAX) NOT NULL
)
GO

SET IDENTITY_INSERT [dbo].[SanPham] ON 

INSERT [dbo].[SanPham] ([IDSanPham], [PhanLoai], [TenSP], [NhaSX], [Anh], [GiaBan], [TonKho], [Mota]) VALUES (2, N'LikeNew - 99%', N'iPhone 15', N'Apple', N'https://doctruyentranh.net.vn/ckfinder/userfiles/images/doc_truyen_tranh_doremon_chap_36_nghe_thuat_lam_truyen_tranh_001.jpg', 20256000.00, 45, N'Sản phẩm của Apple')
INSERT [dbo].[SanPham] ([IDSanPham], [PhanLoai], [TenSP], [NhaSX], [Anh], [GiaBan], [TonKho], [Mota]) VALUES (3, N'New - FullBox', N'iPhone 14 Pro', N'Apple', N'https://cf.shopee.vn/file/2b4a3594582b832b864bfde382334397', 22805000.00, 35, N'Sản phẩm của Apple')
SET IDENTITY_INSERT [dbo].[SanPham] OFF
GO
SET IDENTITY_INSERT [dbo].[NguoiDung] ON 

INSERT [dbo].[NguoiDung] ([UserID], [FullName], [Ngaysinh], [GioiTinh], [Anh], [Diachi], [Phone], [Email], [Password]) VALUES (1, N'Nguyễn Tiến Dũng', CAST(N'2001-04-06' AS Date), 1, NULL, N'Ha Noi', N'091233445', N'dung@gmail.com', N'123456')
INSERT [dbo].[NguoiDung] ([UserID], [FullName], [Ngaysinh], [GioiTinh], [Anh], [Diachi], [Phone], [Email], [Password]) VALUES (2, N'Nguyễn Công Mạnh', CAST(N'2022-12-14' AS Date), 1, NULL, NULL, N'0346358829', N'manh@gmail.com', N'123456')
SET IDENTITY_INSERT [dbo].[NguoiDung] OFF
GO
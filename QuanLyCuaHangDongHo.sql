USE [master]
GO

/****** Object:  Database [QuanLyCuaHangDongHo] ******/
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'QuanLyCuaHangDongHo')
    DROP DATABASE [QuanLyCuaHangDongHo]
GO

CREATE DATABASE [QuanLyCuaHangDongHo]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'QuanLyCuaHangDongHo', FILENAME = N'D:\QuanLyCuaHangDongHo.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'QuanLyCuaHangDongHo_log', FILENAME = N'D:\QuanLyCuaHangDongHo_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT
GO

ALTER DATABASE [QuanLyCuaHangDongHo] SET COMPATIBILITY_LEVEL = 150
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [QuanLyCuaHangDongHo].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET ARITHABORT OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET  DISABLE_BROKER 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET RECOVERY SIMPLE 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET  MULTI_USER 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET DB_CHAINING OFF 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET QUERY_STORE = OFF
GO

USE [QuanLyCuaHangDongHo]
GO

/****** Object:  Table [dbo].[NhaCungCap] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[NhaCungCap](
	[MaNCC] [varchar](10) NOT NULL,
	[TenNCC] [nvarchar](100) NOT NULL,
	[DiaChi] [nvarchar](200) NULL,
	[SDT] [varchar](15) NULL,
	[Email] [varchar](100) NULL,
	[MoTa] [nvarchar](255) NULL,
 CONSTRAINT [PK_NhaCungCap] PRIMARY KEY CLUSTERED 
(
	[MaNCC] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Object:  Table [dbo].[NhanVien] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[NhanVien](
	[MaNhanVien] [varchar](10) NOT NULL,
	[TenNhanVien] [nvarchar](100) NULL,
	[NgaySinh] [date] NULL,
	[DiaChi] [nvarchar](200) NULL,
	[SDT] [varchar](15) NULL,
	[Email] [varchar](100) NULL,
	[NgayVaoLam] [date] NULL,
 CONSTRAINT [PK_NhanVien] PRIMARY KEY CLUSTERED 
(
	[MaNhanVien] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

/****** Object:  Table [dbo].[DongHo] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DongHo](
	[MaDongHo] [varchar](10) NOT NULL,
	[TenDongHo] [nvarchar](100) NULL,
	[DonViTinh] [nvarchar](50) NULL,
	[DonGia] [decimal](18, 0) NULL,
	[SoLuong] [int] NULL,
	[MaNCC] [varchar](10) NOT NULL,
 CONSTRAINT [PK_DongHo] PRIMARY KEY CLUSTERED 
(
	[MaDongHo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/* Thêm khóa ngoại cho DongHo */
ALTER TABLE [dbo].[DongHo]  WITH CHECK ADD  CONSTRAINT [FK_DongHo_NCC] FOREIGN KEY([MaNCC])
REFERENCES [dbo].[NhaCungCap] ([MaNCC])
GO

/****** Object:  Table [dbo].[HoaDon] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HoaDon](
	[SoHoaDon] [int] IDENTITY(1,1) NOT NULL,
	[MaNhanVien] [varchar](10) NOT NULL,
	[NgayLap] [datetime] NULL,
	[TongTien] [decimal](18, 0) NULL,
 CONSTRAINT [PK_HoaDon] PRIMARY KEY CLUSTERED 
(
	[SoHoaDon] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/* Thêm khóa ngoại cho HoaDon */
ALTER TABLE [dbo].[HoaDon]  WITH CHECK ADD  CONSTRAINT [FK_HoaDon_NhanVien] FOREIGN KEY([MaNhanVien])
REFERENCES [dbo].[NhanVien] ([MaNhanVien])
GO

/****** Object:  Table [dbo].[ChiTietHoaDon] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChiTietHoaDon](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[MaDongHo] [varchar](10) NOT NULL,
	[SoHoaDon] [int] NOT NULL,
	[DonGia] [decimal](18, 0) NULL,
	[SoLuong] [int] NULL,
 CONSTRAINT [PK_ChiTietHoaDon] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/* Thêm khóa ngoại cho ChiTietHoaDon */
ALTER TABLE [dbo].[ChiTietHoaDon]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietHoaDon_HoaDon] FOREIGN KEY([SoHoaDon])
REFERENCES [dbo].[HoaDon] ([SoHoaDon]) ON DELETE CASCADE
GO
ALTER TABLE [dbo].[ChiTietHoaDon]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietHoaDon_DongHo] FOREIGN KEY([MaDongHo])
REFERENCES [dbo].[DongHo] ([MaDongHo])
GO

/****** Object:  Table [dbo].[PhieuNhap] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PhieuNhap](
	[MaPhieu] [int] IDENTITY(1,1) NOT NULL,
	[MaNhanVien] [varchar](10) NOT NULL,
	[NgayLapPhieu] [datetime] NULL,
	[GhiChu] [nvarchar](200) NULL,
 CONSTRAINT [PK_PhieuNhap] PRIMARY KEY CLUSTERED 
(
	[MaPhieu] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/* Thêm khóa ngoại cho PhieuNhap */
ALTER TABLE [dbo].[PhieuNhap]  WITH CHECK ADD  CONSTRAINT [FK_PhieuNhap_NhanVien] FOREIGN KEY([MaNhanVien])
REFERENCES [dbo].[NhanVien] ([MaNhanVien])
GO

/****** Object:  Table [dbo].[ChiTietPhieuNhap] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChiTietPhieuNhap](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[MaPhieu] [int] NOT NULL,
	[MaDongHo] [varchar](10) NOT NULL,
	[SoLuongNhap] [int] NULL,
	[DonGiaNhap] [decimal](18, 0) NULL,
 CONSTRAINT [PK_ChiTietPhieuNhap] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/* Thêm khóa ngoại cho ChiTietPhieuNhap */
ALTER TABLE [dbo].[ChiTietPhieuNhap]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietPhieuNhap_PhieuNhap] FOREIGN KEY([MaPhieu])
REFERENCES [dbo].[PhieuNhap] ([MaPhieu]) ON DELETE CASCADE
GO
ALTER TABLE [dbo].[ChiTietPhieuNhap]  WITH CHECK ADD  CONSTRAINT [FK_ChiTietPhieuNhap_DongHo] FOREIGN KEY([MaDongHo])
REFERENCES [dbo].[DongHo] ([MaDongHo])
GO

/****** Object:  Table [dbo].[TaiKhoan] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TaiKhoan](
	[MaNhanVien] [varchar](10) NOT NULL,
	[MatKhau] [varchar](50) NULL,
	[Quyen] [int] NULL,
 CONSTRAINT [PK_TaiKhoan] PRIMARY KEY CLUSTERED 
(
	[MaNhanVien] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[TaiKhoan]  WITH CHECK ADD  CONSTRAINT [FK_TaiKhoan_NhanVien] FOREIGN KEY([MaNhanVien])
REFERENCES [dbo].[NhanVien] ([MaNhanVien])
GO

/****** Object:  Table [dbo].[ChamCong] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChamCong](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[MaNhanVien] [varchar](10) NOT NULL,
	[Ngay] [int] NULL,
	[Thang] [int] NULL,
	[Nam] [int] NULL,
 CONSTRAINT [PK_ChamCong] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[ChamCong]  WITH CHECK ADD  CONSTRAINT [FK_ChamCong_NhanVien] FOREIGN KEY([MaNhanVien])
REFERENCES [dbo].[NhanVien] ([MaNhanVien])
GO


/* NHẬP DỮ LIỆU MẪU */

INSERT [dbo].[NhaCungCap] ([MaNCC], [TenNCC], [DiaChi], [SDT], [Email], [MoTa]) VALUES (N'NCC01', N'Casio VN', N'Q1, TP.HCM', '0909123456', 'contact@casio.vn', N'Đồng hồ điện tử')
INSERT [dbo].[NhaCungCap] ([MaNCC], [TenNCC], [DiaChi], [SDT], [Email], [MoTa]) VALUES (N'NCC02', N'Rolex HN', N'Hoàn Kiếm, HN', '0918888999', 'sales@rolex.vn', N'Đồng hồ cao cấp')
GO

INSERT [dbo].[DongHo] ([MaDongHo], [MaNCC], [TenDongHo], [DonViTinh], [DonGia], [SoLuong]) VALUES (N'DH01', N'NCC01', N'Casio G-Shock', N'Cái', 3500000, 20)
INSERT [dbo].[DongHo] ([MaDongHo], [MaNCC], [TenDongHo], [DonViTinh], [DonGia], [SoLuong]) VALUES (N'DH02', N'NCC02', N'Rolex Submariner', N'Cái', 350000000, 5)
GO

INSERT [dbo].[NhanVien] ([MaNhanVien], [TenNhanVien], [NgaySinh], [DiaChi], [SDT], [Email], [NgayVaoLam]) VALUES (N'NV01', N'Nguyễn Quản Lý', CAST(N'1990-01-01' AS Date), N'Hà Nội', '0909111222', 'quanly@shop.com', CAST(N'2020-01-01' AS Date))
INSERT [dbo].[NhanVien] ([MaNhanVien], [TenNhanVien], [NgaySinh], [DiaChi], [SDT], [Email], [NgayVaoLam]) VALUES (N'NV02', N'Trần Thu Ngân', CAST(N'1995-05-05' AS Date), N'Hải Phòng', '0909333444', 'ngan@shop.com', CAST(N'2023-06-15' AS Date))
GO

INSERT [dbo].[TaiKhoan] ([MaNhanVien], [MatKhau], [Quyen]) VALUES (N'NV01', N'admin', 1)
INSERT [dbo].[TaiKhoan] ([MaNhanVien], [MatKhau], [Quyen]) VALUES (N'NV02', N'123', 2)
GO

INSERT [dbo].[ChamCong] ([MaNhanVien], [Ngay], [Thang], [Nam]) VALUES (N'NV01', 1, 11, 2025)
INSERT [dbo].[ChamCong] ([MaNhanVien], [Ngay], [Thang], [Nam]) VALUES (N'NV02', 1, 11, 2025)
GO

INSERT [dbo].[PhieuNhap] ([MaNhanVien], [NgayLapPhieu], [GhiChu]) VALUES (N'NV01', CAST(N'2025-10-20 08:00:00' AS DateTime), N'Nhập lô đầu tháng')
INSERT [dbo].[ChiTietPhieuNhap] ([MaPhieu], [MaDongHo], [SoLuongNhap], [DonGiaNhap]) VALUES (1, N'DH01', 10, 2800000)
GO

INSERT [dbo].[HoaDon] ([MaNhanVien], [NgayLap], [TongTien]) VALUES (N'NV02', CAST(N'2025-11-18 10:00:00' AS DateTime), 3500000)
INSERT [dbo].[ChiTietHoaDon] ([MaDongHo], [SoHoaDon], [DonGia], [SoLuong]) VALUES (N'DH01', 1, 3500000, 1)
GO

USE [master]
GO
ALTER DATABASE [QuanLyCuaHangDongHo] SET  READ_WRITE 
GO
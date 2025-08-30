using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace QLDIENTHOAI.Models
{
    /// Entity Framework DbContext cho database QLBanHangWeb
    /// Quản lý kết nối và mapping các entity với database tables
    /// Hỗ trợ quản lý sản phẩm điện thoại và người dùng
    public partial class QLDIENTHOAIContext : DbContext
    {
        /// Constructor - Khởi tạo context mặc định
        public QLDIENTHOAIContext()
        {
        }

        /// Constructor với dependency injection options
        /// Được inject từ DI container trong Program.cs
        public QLDIENTHOAIContext(DbContextOptions<QLDIENTHOAIContext> options)
            : base(options)
        {
        }

        /// DbSet đại diện cho bảng SanPham trong database
        public virtual DbSet<SanPham> SanPhams { get; set; }
        
        /// DbSet đại diện cho bảng NguoiDung trong database
        public virtual DbSet<NguoiDung> NguoiDungs { get; set; }

        /// Cấu hình kết nối database
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            /// Connection string đã được cấu hình trong Program.cs
        }

        /// Cấu hình model mapping
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "SQL_Latin1_General_CP1_CI_AS");

            /// Cấu hình entity SanPham
            modelBuilder.Entity<SanPham>(entity =>
            {
                entity.ToTable("SanPham");

                entity.Property(e => e.IDSanPham).HasColumnName("IDSanPham");

                entity.Property(e => e.Anh).IsRequired();

                entity.Property(e => e.TenSP)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.Mota).IsRequired();

                entity.Property(e => e.GiaBan)
                    .IsRequired();

                entity.Property(e => e.NhaSX)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.PhanLoai)
                    .IsRequired()
                    .HasMaxLength(500);
            });

            /// Cấu hình entity NguoiDung
            modelBuilder.Entity<NguoiDung>(entity =>
            {
                entity.HasKey(e => e.UserId)
                    .HasName("PK__NguoiDun__1788CCACAAD96A69");

                entity.ToTable("NguoiDung");

                entity.Property(e => e.UserId).HasColumnName("UserID");

                entity.Property(e => e.Diachi).HasMaxLength(500);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.FullName)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Ngaysinh).HasColumnType("date");

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Phone)
                    .IsRequired()
                    .HasMaxLength(20);
                    
                entity.Property(e => e.LoaiNguoiDung)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValue("Chi xem");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}

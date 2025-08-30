using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QLDIENTHOAI.Models
{
    /// Model đại diện cho bảng SanPham trong database
    /// Chứa thông tin sản phẩm điện thoại
    public partial class SanPham
    {
        /// Khóa chính - ID sản phẩm
        [Key]
        public int IDSanPham { get; set; }
        
        /// Phân loại sản phẩm (New, LikeNew, Used...)
        [Required(ErrorMessage = "Vui lòng chọn phân loại")]
        public string PhanLoai { get; set; }
        
        /// Tên sản phẩm
        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        public string TenSP { get; set; }
        
        /// Nhà sản xuất
        [Required(ErrorMessage = "Nhà sản xuất không được để trống")]
        public string NhaSX { get; set; }
        
        /// URL hình ảnh sản phẩm
        [Required(ErrorMessage = "Vui lòng nhập link ảnh")]
        [Display(Name = "Link Ảnh")]
        public string Anh { get; set; }
        
        /// Giá bán (VNĐ)
        [Required(ErrorMessage = "Giá bán không được để trống")]
        [Range(1, int.MaxValue, ErrorMessage = "Giá bán phải lớn hơn 0")]
        public int GiaBan { get; set; }
        
        /// Số lượng tồn kho
        [Required(ErrorMessage = "Tồn kho không được để trống")]
        [Range(0, int.MaxValue, ErrorMessage = "Tồn kho không được âm")]
        public int TonKho { get; set; }
        
        /// Mô tả chi tiết sản phẩm
        [Required(ErrorMessage = "Mô tả không được để trống")]
        public string Mota { get; set; }
    }
}

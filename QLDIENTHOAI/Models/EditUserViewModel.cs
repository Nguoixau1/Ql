using System;
using System.ComponentModel.DataAnnotations;

namespace QLDIENTHOAI.Models
{
    /// ViewModel dành cho việc chỉnh sửa thông tin người dùng
    /// Khác với NguoiDung model ở chỗ mật khẩu là tùy chọn
    public class EditUserViewModel
    {
        /// ID người dùng
        public int UserId { get; set; }
        
        /// Họ và tên đầy đủ
        [Required(ErrorMessage = "Họ tên không được để trống")]
        [StringLength(100, ErrorMessage = "Họ tên không được quá 100 ký tự")]
        [Display(Name = "Họ tên")]
        public string FullName { get; set; }
        
        /// Ngày sinh
        [Required(ErrorMessage = "Ngày sinh không được để trống")]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày sinh")]
        public DateTime Ngaysinh { get; set; }
        
        /// Giới tính (true = Nam, false = Nữ)
        [Display(Name = "Giới tính")]
        public bool GioiTinh { get; set; }
        
        /// URL ảnh đại diện
        [Display(Name = "Ảnh đại diện")]
        public string Anh { get; set; }
        
        /// Địa chỉ liên lạc
        [StringLength(200, ErrorMessage = "Địa chỉ không được quá 200 ký tự")]
        [Display(Name = "Địa chỉ")]
        public string Diachi { get; set; }
        
        /// Số điện thoại
        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [RegularExpression(@"^[0-9]{10,11}$", ErrorMessage = "Số điện thoại phải có 10-11 chữ số")]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; }
        
        /// Địa chỉ email
        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email")]
        public string Email { get; set; }
        
        /// Mật khẩu mới (tùy chọn - để trống nếu không đổi)
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu mới (tùy chọn)")]
        public string Password { get; set; }
        
        /// Loại người dùng (Admin, Nhan vien, Chi xem)
        [Display(Name = "Loại người dùng")]
        public string LoaiNguoiDung { get; set; }
    }
}

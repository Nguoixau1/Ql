using Microsoft.AspNetCore.Http;

namespace QLDIENTHOAI.Models
{
    /// Extension methods để kiểm tra quyền hạn người dùng
    /// Sử dụng session để xác định vai trò và quyền của người dùng
    public static class AuthorizationHelper
    {
        /// Các hằng số định nghĩa loại người dùng
        public const string ADMIN = "Admin";
        public const string NHAN_VIEN = "Nhan vien";

        /// Kiểm tra xem người dùng có phải Admin không
        public static bool IsAdmin(this HttpContext context)
        {
            var userRole = context.Session.GetString("LoaiNguoiDung");
            return userRole == ADMIN;
        }

        /// Kiểm tra quyền chỉnh sửa (Admin + Nhân viên)
        public static bool CanEdit(this HttpContext context)
        {
            var userRole = context.Session.GetString("LoaiNguoiDung");
            return userRole == ADMIN || userRole == NHAN_VIEN;
        }

        /// Kiểm tra quyền xóa (chỉ Admin)
        public static bool CanDelete(this HttpContext context)
        {
            var userRole = context.Session.GetString("LoaiNguoiDung");
            return userRole == ADMIN;
        }

        /// Kiểm tra quyền quản lý người dùng (chỉ Admin)
        public static bool CanManageUsers(this HttpContext context)
        {
            var userRole = context.Session.GetString("LoaiNguoiDung");
            return userRole == ADMIN;
        }
    }
}

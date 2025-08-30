using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLDIENTHOAI.Models;

namespace QLDIENTHOAI.Controllers
{
    /// Controller quản lý các chức năng liên quan đến sản phẩm điện thoại
    /// Bao gồm: CRUD sản phẩm, đăng nhập, đăng ký, logout
    public class DienThoaiController : Controller
    {
        /// Dependency injection cho database context
        private readonly QLDIENTHOAIContext _context;

        /// Constructor - Khởi tạo controller với database context
        public DienThoaiController(QLDIENTHOAIContext context)
        {
            _context = context;
        }

        /// GET: DienThoai - Hiển thị danh sách tất cả sản phẩm điện thoại
        public async Task<IActionResult> Index()
        {
            /// Lấy tất cả sản phẩm từ database
            var sanPhams = await _context.SanPhams.ToListAsync();
            return View(sanPhams);
        }

        /// GET: DienThoai/Details/5 - Hiển thị chi tiết một sản phẩm điện thoại
        public async Task<IActionResult> Details(int? id)
        {
            /// Kiểm tra ID có hợp lệ không
            if (id == null)
            {
                return NotFound();
            }

            /// Tìm sản phẩm theo ID
            var sanPham = await _context.SanPhams
                .FirstOrDefaultAsync(m => m.IDSanPham == id);
            
            /// Kiểm tra sản phẩm có tồn tại không
            if (sanPham == null)
            {
                return NotFound();
            }

            return View(sanPham);
        }

        /// GET: DienThoai/Create - Hiển thị form tạo sản phẩm mới
        public IActionResult Create()
        {
            /// Chỉ Admin và Nhân viên mới được thêm sản phẩm
            if (!HttpContext.CanEdit())
            {
                TempData["ErrorMessage"] = "Bạn không có quyền thực hiện chức năng này!";
                return RedirectToAction(nameof(Index));
            }
            return View();
        }

        /// POST: DienThoai/Create - Xử lý tạo sản phẩm mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IDSanPham,PhanLoai,TenSP,NhaSX,Anh,GiaBan,TonKho,Mota")] SanPham sanPham)
        {
            /// Kiểm tra quyền trước khi thêm
            if (!HttpContext.CanEdit())
            {
                TempData["ErrorMessage"] = "Bạn không có quyền thực hiện chức năng này!";
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                /// Đảm bảo các trường bắt buộc không null
                if (string.IsNullOrEmpty(sanPham.Mota))
                {
                    TempData["ErrorMessage"] = "Mô tả không được để trống!";
                    return View(sanPham);
                }
                
                if (string.IsNullOrEmpty(sanPham.PhanLoai))
                {
                    TempData["ErrorMessage"] = "Vui lòng chọn phân loại!";
                    return View(sanPham);
                }
                
                try
                {
                    _context.Add(sanPham);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Thêm sản phẩm thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Có lỗi xảy ra khi thêm sản phẩm: {ex.Message}";
                }
            }
            return View(sanPham);
        }

        /// GET: DienThoai/Edit/5 - Trang sửa thông tin điện thoại
        public async Task<IActionResult> Edit(int? id)
        {
            /// Chỉ Admin và Nhân viên mới được sửa sản phẩm
            if (!HttpContext.CanEdit())
            {
                TempData["ErrorMessage"] = "Bạn không có quyền thực hiện chức năng này!";
                return RedirectToAction(nameof(Index));
            }

            if (id == null)
            {
                return NotFound();
            }

            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null)
            {
                return NotFound();
            }
            return View(sanPham);
        }

        /// POST: DienThoai/Edit/ - Xử lý cập nhật điện thoại
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IDSanPham,PhanLoai,TenSP,NhaSX,Anh,GiaBan,TonKho,Mota")] SanPham sanPham)
        {
            /// Kiểm tra quyền trước khi sửa
            if (!HttpContext.CanEdit())
            {
                TempData["ErrorMessage"] = "Bạn không có quyền thực hiện chức năng này!";
                return RedirectToAction(nameof(Index));
            }

            if (id != sanPham.IDSanPham)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sanPham);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật sản phẩm thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SPExists(sanPham.IDSanPham))
                    {
                        TempData["ErrorMessage"] = "Sản phẩm không tồn tại!";
                        return NotFound();
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "Có xung đột dữ liệu, vui lòng thử lại!";
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Có lỗi xảy ra khi cập nhật sản phẩm: {ex.Message}";
                }
                return RedirectToAction(nameof(Index));
            }
            return View(sanPham);
        }

        /// GET: DienThoai/Delete/5 - Trang xác nhận xóa điện thoại
        public async Task<IActionResult> Delete(int? id)
        {
            /// Chỉ Admin mới được xóa sản phẩm
            if (!HttpContext.CanDelete())
            {
                TempData["ErrorMessage"] = "Bạn không có quyền thực hiện chức năng này!";
                return RedirectToAction(nameof(Index));
            }

            if (id == null)
            {
                return NotFound();
            }

            var sanPham = await _context.SanPhams
                .FirstOrDefaultAsync(m => m.IDSanPham == id);
            if (sanPham == null)
            {
                return NotFound();
            }

            return View(sanPham);
        }

        /// POST: DienThoai/Delete/5 - Xử lý xóa điện thoại
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            /// Kiểm tra quyền trước khi xóa
            if (!HttpContext.CanDelete())
            {
                TempData["ErrorMessage"] = "Bạn không có quyền thực hiện chức năng này!";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var sanPham = await _context.SanPhams.FindAsync(id);
                if (sanPham == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy sản phẩm cần xóa!";
                    return RedirectToAction(nameof(Index));
                }

                _context.SanPhams.Remove(sanPham);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa sản phẩm thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Có lỗi xảy ra khi xóa sản phẩm: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        /// GET: DienThoai/Register - Trang đăng ký tài khoản
        public IActionResult Register()
        {
            return View();
        }

        /// POST: DienThoai/Register - Xử lý đăng ký tài khoản
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register([Bind("UserId,FullName,Ngaysinh,GioiTinh,Anh,Diachi,Phone,Email,Password,ConfirmPassword,LoaiNguoiDung")] NguoiDung nguoiDung)
        {
            if (ModelState.IsValid)
            {
                /// Kiểm tra email đã tồn tại
                var checkEmail = _context.NguoiDungs.SingleOrDefault(x => x.Email.Trim().ToLower() == nguoiDung.Email.Trim().ToLower());
                if (checkEmail != null)
                {
                    TempData["ErrorMessage"] = "Địa chỉ Email đã tồn tại!";
                    return View(nguoiDung);
                }
                
                /// Kiểm tra số điện thoại đã tồn tại
                var checkPhone = _context.NguoiDungs.SingleOrDefault(x => x.Phone == nguoiDung.Phone);
                if (checkPhone != null)
                {
                    TempData["ErrorMessage"] = "Số điện thoại đã tồn tại!";
                    return View(nguoiDung);
                }

                /// Kiểm tra mật khẩu xác nhận
                if (nguoiDung.Password != nguoiDung.ConfirmPassword)
                {
                    TempData["ErrorMessage"] = "Mật khẩu xác nhận không khớp!";
                    return View(nguoiDung);
                }
                
                try
                {
                    /// Lưu người dùng vào database trước
                    _context.Add(nguoiDung);
                    await _context.SaveChangesAsync();
                    
                    /// Sau đó mới set session với UserId đã được tạo
                    HttpContext.Session.SetString("MaKh", nguoiDung.UserId.ToString());
                    HttpContext.Session.SetString("TenKh", nguoiDung.FullName.ToString());
                    HttpContext.Session.SetString("Email", nguoiDung.Email.Trim().ToLower());
                    HttpContext.Session.SetString("LoaiNguoiDung", nguoiDung.LoaiNguoiDung);
                    
                    TempData["SuccessMessage"] = "Đăng ký tài khoản thành công!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Có lỗi xảy ra khi đăng ký: {ex.Message}";
                }
            }
            return View(nguoiDung);
        }

        /// GET: DienThoai/Login - Trang đăng nhập
        public IActionResult Login()
        {
            return View();
        }

        /// POST: DienThoai/Login - Xử lý đăng nhập
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ thông tin đăng nhập!";
                return View();
            }

            var user = _context.NguoiDungs.SingleOrDefault(x => x.Email.Trim().ToLower() == email.Trim().ToLower() && x.Password == password);
            if (user != null)
            {
                HttpContext.Session.SetString("MaKh", user.UserId.ToString());
                HttpContext.Session.SetString("TenKh", user.FullName.ToString());
                HttpContext.Session.SetString("Email", user.Email.Trim().ToLower());
                HttpContext.Session.SetString("LoaiNguoiDung", user.LoaiNguoiDung);
                TempData["SuccessMessage"] = $"Chào mừng {user.FullName} đăng nhập thành công!";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Đăng nhập thất bại! Kiểm tra lại thông tin đăng nhập.";
                return View();
            }
        }

        /// POST: DienThoai/Logout - Đăng xuất
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); /// Remove session
            TempData["SuccessMessage"] = "Đăng xuất thành công!";
            return RedirectToAction("Login");
        }

        /// Kiểm tra sản phẩm có tồn tại hay không
        private bool SPExists(int id)
        {
            return _context.SanPhams.Any(e => e.IDSanPham == id);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLDIENTHOAI.Models;

namespace QLDIENTHOAI.Controllers
{
    /// Controller quản lý người dùng
    /// Bao gồm: CRUD người dùng, phân quyền, xem danh sách
    public class UserController : Controller
    {
        /// Dependency injection cho database context
        private readonly QLDIENTHOAIContext _context;

        /// Constructor - Khởi tạo controller với database context
        public UserController(QLDIENTHOAIContext context)
        {
            _context = context;
        }

        /// GET: User - Hiển thị danh sách người dùng
        public async Task<IActionResult> Index()
        {
            /// Chỉ Admin mới được quản lý người dùng
            if (!HttpContext.CanManageUsers())
            {
                TempData["ErrorMessage"] = "Bạn không có quyền truy cập chức năng này!";
                return RedirectToAction("Index", "DienThoai");
            }

            var users = await _context.NguoiDungs.ToListAsync();
            return View(users);
        }

        /// GET: User/Details/5 - Xem chi tiết người dùng
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.NguoiDungs.FirstOrDefaultAsync(m => m.UserId == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        /// GET: User/Create - Hiển thị form tạo người dùng mới
        public IActionResult Create()
        {
            /// Chỉ Admin mới được tạo người dùng
            if (!HttpContext.CanManageUsers())
            {
                TempData["ErrorMessage"] = "Bạn không có quyền thực hiện chức năng này!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.LoaiNguoiDung = new List<string> { "Admin", "Nhan vien", "Chi xem" };
            return View();
        }

        /// POST: User/Create - Xử lý tạo người dùng mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UserId,FullName,Ngaysinh,GioiTinh,Anh,Diachi,Phone,Email,Password,LoaiNguoiDung,ConfirmPassword")] NguoiDung nguoiDung)
        {
            if (ModelState.IsValid)
            {
                /// Kiểm tra email đã tồn tại
                var checkEmail = _context.NguoiDungs.SingleOrDefault(x => x.Email.Trim().ToLower() == nguoiDung.Email.Trim().ToLower());
                if (checkEmail != null)
                {
                    TempData["ErrorMessage"] = "Địa chỉ Email đã tồn tại!";
                    ViewBag.LoaiNguoiDung = new List<string> { "Admin", "Nhan vien", "Chi xem" };
                    return View(nguoiDung);
                }
                
                /// Kiểm tra số điện thoại đã tồn tại
                var checkPhone = _context.NguoiDungs.SingleOrDefault(x => x.Phone == nguoiDung.Phone);
                if (checkPhone != null)
                {
                    TempData["ErrorMessage"] = "Số điện thoại đã tồn tại!";
                    ViewBag.LoaiNguoiDung = new List<string> { "Admin", "Nhan vien", "Chi xem" };
                    return View(nguoiDung);
                }

                try
                {
                    _context.Add(nguoiDung);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Thêm người dùng thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = $"Có lỗi xảy ra khi thêm người dùng: {ex.Message}";
                    ViewBag.LoaiNguoiDung = new List<string> { "Admin", "Nhan vien", "Chi xem" };
                }
            }
            
            ViewBag.LoaiNguoiDung = new List<string> { "Admin", "Nhan vien", "Chi xem" };
            return View(nguoiDung);
        }

        /// GET: User/Edit/5 - Hiển thị form chỉnh sửa người dùng
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.NguoiDungs.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var editModel = new EditUserViewModel
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Ngaysinh = user.Ngaysinh,
                GioiTinh = user.GioiTinh,
                Anh = user.Anh,
                Diachi = user.Diachi,
                LoaiNguoiDung = user.LoaiNguoiDung,
                Password = "" /// Để trống
            };

            return View(editModel);
        }

        /// POST: User/Edit/5 - Xử lý chỉnh sửa người dùng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditUserViewModel editModel)
        {
            if (id != editModel.UserId)
            {
                TempData["ErrorMessage"] = "ID không hợp lệ!";
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    /// Lấy thông tin user hiện tại từ database
                    var existingUser = await _context.NguoiDungs.FindAsync(id);
                    if (existingUser == null)
                    {
                        TempData["ErrorMessage"] = "Không tìm thấy người dùng!";
                        return NotFound();
                    }

                    /// Kiểm tra email đã tồn tại (trừ chính user hiện tại)
                    var checkEmail = _context.NguoiDungs.SingleOrDefault(x => x.Email.Trim().ToLower() == editModel.Email.Trim().ToLower() && x.UserId != id);
                    if (checkEmail != null)
                    {
                        TempData["ErrorMessage"] = "Địa chỉ Email đã tồn tại!";
                        return View(editModel);
                    }
                    
                    /// Kiểm tra số điện thoại đã tồn tại (trừ chính user hiện tại)
                    var checkPhone = _context.NguoiDungs.SingleOrDefault(x => x.Phone == editModel.Phone && x.UserId != id);
                    if (checkPhone != null)
                    {
                        TempData["ErrorMessage"] = "Số điện thoại đã tồn tại!";
                        return View(editModel);
                    }

                    /// Cập nhật thông tin
                    existingUser.FullName = editModel.FullName;
                    existingUser.Email = editModel.Email;
                    existingUser.Phone = editModel.Phone;
                    existingUser.Ngaysinh = editModel.Ngaysinh;
                    existingUser.GioiTinh = editModel.GioiTinh;
                    existingUser.Anh = editModel.Anh;
                    existingUser.Diachi = editModel.Diachi;

                    /// Chỉ Admin mới có thể thay đổi quyền hạn người dùng
                    if (HttpContext.IsAdmin() && !string.IsNullOrEmpty(editModel.LoaiNguoiDung))
                    {
                        existingUser.LoaiNguoiDung = editModel.LoaiNguoiDung;
                    }

                    /// Chỉ cập nhật mật khẩu nếu có nhập mật khẩu mới
                    if (!string.IsNullOrEmpty(editModel.Password))
                    {
                        existingUser.Password = editModel.Password;
                    }

                    _context.Update(existingUser);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật thông tin người dùng thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UserExists(editModel.UserId))
                    {
                        TempData["ErrorMessage"] = "Người dùng không tồn tại!";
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
                    TempData["ErrorMessage"] = $"Có lỗi xảy ra khi cập nhật người dùng: {ex.Message}";
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Vui lòng kiểm tra lại thông tin nhập vào!";
            }
            return View(editModel);
        }

        /// GET: User/Delete/5 - Hiển thị trang xác nhận xóa
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _context.NguoiDungs.FirstOrDefaultAsync(m => m.UserId == id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        /// POST: User/Delete/5 - Xử lý xóa người dùng
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var user = await _context.NguoiDungs.FindAsync(id);
                if (user == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy người dùng cần xóa!";
                    return RedirectToAction(nameof(Index));
                }

                _context.NguoiDungs.Remove(user);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xóa người dùng thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Có lỗi xảy ra khi xóa người dùng: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        /// Kiểm tra người dùng có tồn tại hay không
        private bool UserExists(int id)
        {
            return _context.NguoiDungs.Any(e => e.UserId == id);
        }
    }
}

using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;
using eShopping_Web.Models;

namespace eShopping_Web.Controllers
{
    public class TaiKhoanController : Controller
    {
        private e_Shopping_DBEntities db = new e_Shopping_DBEntities();

        // ====== Hàm mã hóa mật khẩu ======
        private string Hash(string input)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                return string.Concat(bytes.Select(b => b.ToString("x2")));
            }
        }

        // ===============================
        //       ĐĂNG KÝ
        // ===============================
        public ActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangKy(DangKyVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Kiểm tra trùng tên đăng nhập
            if (db.KhachHang.Any(x => x.TenDangNhap == model.TenDangNhap))
            {
                ModelState.AddModelError("", "Tên đăng nhập đã tồn tại!");
                return View(model);
            }

            // Tạo tài khoản mới
            var kh = new KhachHang
            {
                HoTen = model.HoTen,
                NgaySinh = model.NgaySinh,
                CMND = model.CMND,
                DiaChi = model.DiaChi,
                DienThoai = model.DienThoai,
                Email = model.Email,
                TenDangNhap = model.TenDangNhap,
                MatKhauHash = Hash(model.MatKhau),
                NgayTao = DateTime.Now
            };

            db.KhachHang.Add(kh);
            db.SaveChanges();

            // Lưu session đăng nhập
            Session["MaKH"] = kh.MaKH;
            Session["TenKH"] = kh.HoTen;

            return RedirectToAction("Index", "TrangChu");
        }

        // ===============================
        //       ĐĂNG NHẬP
        // ===============================
        public ActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangNhap(string tenDN, string matKhau)
        {
            string passHash = Hash(matKhau);

            var kh = db.KhachHang
                .FirstOrDefault(x => x.TenDangNhap == tenDN && x.MatKhauHash == passHash);

            if (kh == null)
            {
                ModelState.AddModelError("", "Sai tên đăng nhập hoặc mật khẩu!");
                return View();
            }

            // Lưu session
            Session["MaKH"] = kh.MaKH;
            Session["TenKH"] = kh.HoTen;

            return RedirectToAction("Index", "TrangChu");
        }

        // ===============================
        //        ĐĂNG XUẤT
        // ===============================
        public ActionResult DangXuat()
        {
            Session.Clear();
            return RedirectToAction("Index", "TrangChu");
        }
    }
}

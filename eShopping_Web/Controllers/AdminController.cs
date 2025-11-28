using System;
using System.Linq;
using System.Web.Mvc;
using eShopping_Web.Models;

namespace eShopping_Web.Controllers
{
    public class AdminController : Controller
    {
        private e_Shopping_DBEntities db = new e_Shopping_DBEntities();

        // ============= TRANG LOGIN =============
        [HttpGet]
        public ActionResult Login()
        {
            if (Session["Admin"] != null)
                return RedirectToAction("Index", "Admin");

            return View();
        }

        [HttpPost]
        public ActionResult Login(string user, string pass)
        {
            if (user == "admin" && pass == "123")
            {
                Session["Admin"] = true;
                return RedirectToAction("Index", "Admin");
            }

            ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
            return View();
        }

        // ============= DASHBOARD =============
        public ActionResult Index()
        {
            if (Session["Admin"] == null)
                return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "Dashboard";
            ViewBag.PageTitle = "Dashboard";

            ViewBag.TongSanPham = db.SanPham.Count();
            ViewBag.TongDonHang = db.DonHang.Count();
            ViewBag.TongKhachHang = db.KhachHang.Count();
            ViewBag.DoanhThu = db.DonHang.Sum(d => (decimal?)d.TongTien) ?? 0;

            return View();
        }

        // ============= LOGOUT =============
        public ActionResult Logout()
        {
            Session.Remove("Admin");
            return RedirectToAction("Login", "Admin");
        }

        // ============= QUẢN LÝ SẢN PHẨM =============
        public ActionResult SanPham()
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "SanPham";
            ViewBag.PageTitle = "Quản lý sản phẩm";

            var ds = db.SanPham.OrderByDescending(x => x.MaSP).ToList();
            return View(ds);
        }

        public ActionResult ThemSanPham()
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "SanPham";
            ViewBag.PageTitle = "Thêm sản phẩm";

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemSanPham(SanPham sp)
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            if (ModelState.IsValid)
            {
                db.SanPham.Add(sp);
                db.SaveChanges();
                return RedirectToAction("SanPham");
            }

            ViewBag.ActiveMenu = "SanPham";
            ViewBag.PageTitle = "Thêm sản phẩm";
            return View(sp);
        }

        public ActionResult SuaSanPham(int id)
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "SanPham";
            ViewBag.PageTitle = "Sửa sản phẩm";

            var sp = db.SanPham.Find(id);
            return View(sp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SuaSanPham(SanPham sp)
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            if (ModelState.IsValid)
            {
                db.Entry(sp).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("SanPham");
            }

            ViewBag.ActiveMenu = "SanPham";
            ViewBag.PageTitle = "Sửa sản phẩm";
            return View(sp);
        }

        public ActionResult XoaSanPham(int id)
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            var sp = db.SanPham.Find(id);
            if (sp != null)
            {
                db.SanPham.Remove(sp);
                db.SaveChanges();
            }
            return RedirectToAction("SanPham");
        }

        // ============= QUẢN LÝ ĐƠN HÀNG =============
        public ActionResult DonHang(string trangThai = "")
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "DonHang";
            ViewBag.PageTitle = "Quản lý đơn hàng";

            var ds = db.DonHang.AsQueryable();

            if (!string.IsNullOrEmpty(trangThai))
            {
                int tt = int.Parse(trangThai); // convert string -> int
                ds = ds.Where(d => d.TrangThaiThanhToan == tt);
            }

            var list = ds.OrderByDescending(d => d.NgayDat).ToList();

            return View(list);
        }

        public ActionResult ChiTietDonHang(int id)
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "DonHang";
            ViewBag.PageTitle = "Chi tiết đơn hàng";

            var don = db.DonHang.Find(id);
            if (don == null) return HttpNotFound();

            var chiTiet = db.ChiTietDonHang
                .Where(c => c.MaDH == id) // FIX: dùng MaDH chuẩn
                .ToList();

            ViewBag.ChiTiet = chiTiet;
            return View(don);
        }


        // ============= QUẢN LÝ KHÁCH HÀNG =============
        public ActionResult KhachHang()
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "KhachHang";
            ViewBag.PageTitle = "Quản lý khách hàng";

            var ds = db.KhachHang
                       .OrderByDescending(k => k.MaKH)
                       .ToList();

            return View(ds);
        }

        public ActionResult ChiTietKhachHang(int id)
        {
            if (Session["Admin"] == null) return RedirectToAction("Login", "Admin");

            ViewBag.ActiveMenu = "KhachHang";
            ViewBag.PageTitle = "Chi tiết khách hàng";

            var kh = db.KhachHang.Find(id);
            if (kh == null) return HttpNotFound();

            var don = db.DonHang.Where(d => d.MaKH == id).ToList();
            ViewBag.DonHang = don;
            ViewBag.TongChiTieu = don.Sum(d => (decimal?)d.TongTien) ?? 0;

            return View(kh);
        }
    }
}

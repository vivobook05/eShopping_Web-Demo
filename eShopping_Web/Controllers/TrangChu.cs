using System.Linq;
using System.Web.Mvc;
using eShopping_Web.Models;

namespace eShopping_Web.Controllers
{
    public class TrangChuController : Controller
    {
        private e_Shopping_DBEntities db = new e_Shopping_DBEntities();

        // GET: /TrangChu
        public ActionResult Index()
        {
            // lấy vài sản phẩm mới / bất kỳ
            var sanPhamMoi = db.SanPham
    .OrderByDescending(p => p.NhomSanPham.TenNhom)
    .Take(8)
    .ToList();


            return View(sanPhamMoi); // View: Views/TrangChu/Index.cshtml
        }

        // Partial: danh mục nhóm sản phẩm
        public PartialViewResult MenuNhom()
        {
            var dsNhom = db.NhomSanPham
                           .OrderBy(n => n.TenNhom)
                           .ToList();

            return PartialView("_MenuNhom", dsNhom);
        }
    }
}

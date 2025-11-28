using eShopping_Web.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace eShopping_Web.Controllers
{
    public class GioHangController : Controller
    {
        private e_Shopping_DBEntities db = new e_Shopping_DBEntities();

        public ActionResult Index()
        {
            var cart = Session["GIOHANG"] as List<CartItem> ?? new List<CartItem>();
            return View(cart);
        }

        public ActionResult Them(int maSP)
        {
            var sp = db.SanPham.Find(maSP);
            if (sp == null) return HttpNotFound();

            var cart = Session["GIOHANG"] as List<CartItem> ?? new List<CartItem>();

            var item = cart.FirstOrDefault(x => x.MaSP == maSP);
            if (item == null)
            {
                cart.Add(new CartItem
                {
                    MaSP = sp.MaSP,
                    TenSP = sp.TenSP,
                    DonGia = sp.DonGia,
                    SoLuong = 1,
                    HinhAnh = sp.HinhAnh
                });
            }
            else
            {
                item.SoLuong++;
            }

            Session["GIOHANG"] = cart;
            return RedirectToAction("Index");
        }

        public ActionResult Xoa(int maSP)
        {
            var cart = Session["GIOHANG"] as List<CartItem>;
            if (cart != null)
            {
                var item = cart.FirstOrDefault(x => x.MaSP == maSP);
                if (item != null) cart.Remove(item);

                Session["GIOHANG"] = cart;
            }

            return RedirectToAction("Index");
        }
    }
}

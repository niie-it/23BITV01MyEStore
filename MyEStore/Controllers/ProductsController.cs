using Microsoft.AspNetCore.Mvc;
using MyEStore.Entities;
using MyEStore.Models;

namespace MyEStore.Controllers
{
    public class ProductsController : Controller
    {
        private readonly MyeStoreContext _ctx;

        public ProductsController(MyeStoreContext ctx)
        {
            _ctx = ctx;
        }

        [HttpGet("~/san-pham/{slug}-{id:int}.html")]
        [HttpGet("/Products/Details/{id:int}")]
        public IActionResult Details(int id)
        {
            var product = _ctx.HangHoas.FirstOrDefault(p => p.MaHh == id);
            return View(product);
        }

        public IActionResult Index()
        {
        var products = _ctx.HangHoas
            .Select(p => new HangHoaVM
            {
                MaHh = p.MaHh,
                TenHh = p.TenHh,
                DonGia = p.DonGia ?? 0,
                Hinh = p.Hinh
            })
            .ToList();
            return View(products);
        }
    }
}

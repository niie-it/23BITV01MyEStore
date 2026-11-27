using Microsoft.AspNetCore.Mvc;
using MyEStore.Entities;

namespace MyEStore.Controllers
{
    public class ProductsController : Controller
    {
        private readonly MyeStoreContext _ctx;

        public ProductsController(MyeStoreContext ctx)
        {
            _ctx = ctx;
        }

        public IActionResult Details(int id)
        {
            var product = _ctx.HangHoas.FirstOrDefault(p => p.MaHh == id);
            return View(product);
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}

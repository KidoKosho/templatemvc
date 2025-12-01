using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly QlhangHoaContext _context;
        public HomeController(ILogger<HomeController> logger, QlhangHoaContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {

            ViewBag.Page_Number = Page_Trang;
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public JsonResult Thv_LoadLoaiHang()
        {
            var loaiHangs = _context.LoaiHangs.ToList();
            return Json(loaiHangs);
        }
        public JsonResult THV_ByLoaiHang(int? id)
        {
            var hangHoas = _context.HangHoas.Where(x => x.Gia > 100).ToList();
            if (id != null && id.Value > 0)
            {
                hangHoas = hangHoas.Where(x => x.MaLoai == id).ToList();
            }
            return Json(hangHoas);
        }
        private int Page_Trang = 3;
        public JsonResult THV_PhanTrang(int? id, int page = 1)
        {
            var hangHoas = _context.HangHoas.ToList();
            if (id != null && id.Value > 0)
            {
                hangHoas = hangHoas.Where(x => x.MaLoai == id).ToList();
            }
            var tongSoTrang = Math.Ceiling((double)hangHoas.Count / Page_Trang);
            var hangHoasPage = hangHoas.Skip((page - 1) * Page_Trang).Take(Page_Trang).ToList();
            return Json(new { data = hangHoasPage, totalPages = tongSoTrang });
        }
    }
}

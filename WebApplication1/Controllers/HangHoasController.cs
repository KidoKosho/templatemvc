using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using Microsoft.Extensions.Logging; // Thêm thư viện ILogger

namespace WebApplication1.Controllers
{
    public class HangHoasController : Controller
    {
        private readonly QlhangHoaContext _context;
        private readonly ILogger<HangHoasController> _logger; // Khai báo ILogger

        // Cập nhật Constructor để nhận ILogger
        public HangHoasController(QlhangHoaContext context, ILogger<HangHoasController> logger)
        {
            _context = context;
            _logger = logger; // Khởi tạo logger
        }

        // GET: HangHoas
        public async Task<IActionResult> Index()
        {
            var qlhangHoaContext = _context.HangHoas.Include(h => h.MaLoaiNavigation);
            return View(await qlhangHoaContext.ToListAsync());
        }

        // GET: HangHoas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hangHoa = await _context.HangHoas
                .Include(h => h.MaLoaiNavigation)
                .FirstOrDefaultAsync(m => m.MaHang == id);
            if (hangHoa == null)
            {
                return NotFound();
            }

            return View(hangHoa);
        }

        // GET: HangHoas/Create
        public IActionResult Create()
        {
            ViewData["MaLoai"] = new SelectList(_context.LoaiHangs, "MaLoai", "TenLoai");
            return View();
        }

        // POST: HangHoas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaHang,MaLoai,TenHang,Gia,Anh")] HangHoa hangHoa)
        {
            // --- BẮT ĐẦU CODE DEBUG CHECK LỖI DÙNG ILogger ---
            if (!ModelState.IsValid)
            {
                _logger.LogError("=== LỖI VALIDATION PHÁT HIỆN ===");
                // Lặp qua tất cả các khóa (tên trường) trong ModelState
                foreach (var modelStateKey in ModelState.Keys)
                {
                    var modelStateVal = ModelState[modelStateKey];
                    // Kiểm tra xem khóa này có lỗi không
                    if (modelStateVal.Errors.Count > 0)
                    {
                        _logger.LogError($"Trường [{modelStateKey}] có lỗi:");
                        // Lặp qua các thông báo lỗi của trường đó
                        foreach (var error in modelStateVal.Errors)
                        {
                            _logger.LogError($"- Lỗi: {error.ErrorMessage}");
                            // Kiểm tra thêm lỗi Type Conversion/Binding
                            if (string.IsNullOrEmpty(error.ErrorMessage) && error.Exception != null)
                            {
                                _logger.LogError($"- Lỗi Binding: {error.Exception.Message}");
                            }
                        }
                    }
                }
                _logger.LogError("=================================");
            }
            // --- KẾT THÚC CODE DEBUG CHECK LỖI ---

            if (ModelState.IsValid)
            {
                _context.Add(hangHoa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaLoai"] = new SelectList(_context.LoaiHangs, "MaLoai", "TenLoai", hangHoa.MaLoai);
            return View(hangHoa);
        }

        // GET: HangHoas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hangHoa = await _context.HangHoas.FindAsync(id);
            if (hangHoa == null)
            {
                return NotFound();
            }
            ViewData["MaLoai"] = new SelectList(_context.LoaiHangs, "MaLoai", "TenLoai", hangHoa.MaLoai);
            return View(hangHoa);
        }

        // POST: HangHoas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaHang,MaLoai,TenHang,Gia,Anh")] HangHoa hangHoa)
        {
            if (id != hangHoa.MaHang)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(hangHoa);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HangHoaExists(hangHoa.MaHang))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaLoai"] = new SelectList(_context.LoaiHangs, "MaLoai", "TenLoai", hangHoa.MaLoai);
            return View(hangHoa);
        }

        // GET: HangHoas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hangHoa = await _context.HangHoas
                .Include(h => h.MaLoaiNavigation)
                .FirstOrDefaultAsync(m => m.MaHang == id);
            if (hangHoa == null)
            {
                return NotFound();
            }

            return View(hangHoa);
        }

        // POST: HangHoas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hangHoa = await _context.HangHoas.FindAsync(id);
            if (hangHoa != null)
            {
                _context.HangHoas.Remove(hangHoa);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HangHoaExists(int id)
        {
            return _context.HangHoas.Any(e => e.MaHang == id);
        }
    }
}
using ExamWeb_ThachHien.Data;
using ExamWeb_ThachHien.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExamWeb_ThachHien.Controllers
{
    public class MusicController : Controller
    {
        private readonly AppDbContext _context;

        public MusicController(AppDbContext context)
        {
            _context = context;
        }

        // INDEX
        public IActionResult Index()
        {
            var ds = _context.DiaNhacs.ToList();

            return View(ds);
        }

        // GET ADD
        public IActionResult Add()
        {
            return View();
        }

        // POST ADD
        [HttpPost]
        public IActionResult Add(DiaNhac d)
        {
            if (ModelState.IsValid)
            {
                _context.DiaNhacs.Add(d);
                _context.SaveChanges();

                TempData["msg"] = "Thêm thành công";

                return RedirectToAction("Index");
            }

            return View(d);
        }

        // GET UPDATE
        public IActionResult Update(int id)
        {
            var d = _context.DiaNhacs.Find(id);

            if (d == null)
            {
                return NotFound();
            }

            return View(d);
        }

        // POST UPDATE
        [HttpPost]
        public IActionResult Update(DiaNhac d)
        {
            if (ModelState.IsValid)
            {
                _context.DiaNhacs.Update(d);
                _context.SaveChanges();

                TempData["msg"] = "Cập nhật thành công";

                return RedirectToAction("Index");
            }

            return View(d);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var d = _context.DiaNhacs.Find(id);
            if (d == null)
            {
                return NotFound();
            }
            _context.DiaNhacs.Remove(d);
            _context.SaveChanges();
            TempData["msg"] = "Xóa thành công";
            return RedirectToAction("Index");
        }
    }
}
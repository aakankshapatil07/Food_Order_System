using FoodOrderSystemProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrderSystemProject.Controllers
{
    public class Food_masterController : Controller
    {
        // GET: Food_masterController
        Food_master fm = new Food_master();
        Food_masterRepository fmr = new Food_masterRepository();
        public ActionResult Index()
        {
            List<Food_master> Food_masterlist = fmr.GetAll();
            return View(Food_masterlist);
        }

        // GET: Food_masterController/Details/5
        public ActionResult Details(int id)
        {
            fm = fmr.GetById(id);
            return View(fm);
        }

        // GET: Food_masterController/Create
        public ActionResult Create()
        {
            Food_catRepository fcr = new Food_catRepository();
            List<Food_cat> l = fcr.GetAll();
            ViewData["l"] = l;
            return View();
        }

        // POST: Food_masterController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Food_master fm,IFormFile file)
        {
            Food_catRepository fcr = new Food_catRepository();
            List<Food_cat> l = fcr.GetAll();

            if (file == null || file.Length == 0)
            {
                return Content("No file selected.");
            }

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", file.FileName);

            if (!Directory.Exists(Path.GetDirectoryName(filePath)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(filePath));
            }

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }


            fm.photo = file.FileName;
            ViewData["l"] = l;
            try
            {
                int x = fmr.Insert(fm);
                if (x > 0)
                    return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
            return View();
        }


        // GET: Food_masterController/Edit/5
        public ActionResult Edit(int id)
        {
            fm = fmr.GetById(id);
            Food_catRepository fcr = new Food_catRepository();
            List<Food_cat> l = fcr.GetAll();
            ViewData["l"] = l;
            return View(fm);
        }

        // POST: Food_masterController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Food_master fm, IFormFile file)
        {

            if (file == null || file.Length == 0)
            {
                return Content("No file selected.");
            }

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", file.FileName);

            if (!Directory.Exists(Path.GetDirectoryName(filePath)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(filePath));
            }

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }


            fm.photo = file.FileName;
            Food_catRepository fcr = new Food_catRepository();
            List<Food_cat> l = fcr.GetAll();
            ViewData["l"] = l;

            try
            {
                int x = fmr.Update(fm);
                if (x > 0)
                    return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
            return View();
        }


        // GET: Food_masterController/Delete/5
        public ActionResult Delete(int id)
        {
            fm = fmr.GetById(id);
            return View(fm);
        }

        // POST: Food_masterController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                int x = fmr.Delete(id);
                if (x > 0)
                    return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
            return View();
        }
    }
}
    


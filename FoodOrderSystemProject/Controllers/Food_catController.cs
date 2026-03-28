using FoodOrderSystemProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrderSystemProject.Controllers
{
    public class Food_catController : Controller
    {
        // GET: Food_catController
        Food_cat fc = new Food_cat();
        Food_catRepository fcr = new Food_catRepository();
        public ActionResult Index()
        {
            List<Food_cat> Food_catlist = fcr.GetAll();
            return View(Food_catlist);

        }

        // GET: Food_catController/Details/5
        public ActionResult Details(int id)
        {
            fc = fcr.GetById(id);
            return View(fc);
        }

        // GET: Food_catController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Food_catController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Food_cat fc)
        {
            try
            {
                int x = fcr.Insert(fc);
                if (x > 0)
                    return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
            return View();
        }

        // GET: Food_catController/Edit/5
        public ActionResult Edit(int id)
        {
            fc = fcr.GetById(id);
            return View(fc);
        }

        // POST: Food_catController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int cat_id, Food_cat fc)
        {
            try
            {
                int x = fcr.Update(fc);
                if (x > 0)
                    return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
            return View();
        }

        // GET: Food_catController/Delete/5
        public ActionResult Delete(int id)
        {
            fc = fcr.GetById(id);
            return View(fc);
        }

        // POST: Food_catController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                int x = fcr.Delete(id);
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

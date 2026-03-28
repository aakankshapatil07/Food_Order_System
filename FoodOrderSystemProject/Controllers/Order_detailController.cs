using FoodOrderSystemProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrderSystemProject.Controllers
{
    public class Order_detailController : Controller
    {
        // GET: Order_detailController
        Order_detail od = new Order_detail();
        Order_detailRepository odr = new Order_detailRepository();
        public ActionResult Index()
        {
            List<Order_detail> Order_detaillist = odr.GetAll();
            return View(Order_detaillist);
        }


        // GET: Order_detailController/Details/5
        public ActionResult Details(int id)
        {
            od = odr.GetById(id);
            return View(od);
        }

        // GET: Order_detailController/Create
        public ActionResult Create()
        {
            Order_MasterRepository omr = new Order_MasterRepository();
            List<Order_Master> l = omr.GetAll();
            ViewData["l"] = l;

            Food_masterRepository fmr = new Food_masterRepository();
            List<Food_master> l1 = fmr.GetAll();
            ViewData["l1"] = l1;
            return View();
        }

        // POST: Order_detailController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Order_detail od)
        {
            Order_MasterRepository omr = new Order_MasterRepository();
            List<Order_Master> l = omr.GetAll();
            ViewData["l"] = l;

            Food_masterRepository fmr = new Food_masterRepository();
            List<Food_master> l1 = fmr.GetAll();
            ViewData["l1"] = l1;
            try
            {
                int x = odr.Insert(od);
                if (x > 0)
                    return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
            return View();
        }

        // GET: Order_detailController/Edit/5
        public ActionResult Edit(int id)
        {
            od = odr.GetById(id);
            Order_MasterRepository omr = new Order_MasterRepository();
            List<Order_Master> l = omr.GetAll();
            ViewData["l"] = l;

            od = odr.GetById(id);
            Food_masterRepository fmr = new Food_masterRepository();
            List<Food_master> l1 = fmr.GetAll();
            ViewData["l1"] = l1;
            return View(od);
        }

        // POST: Order_detailController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int Order_det_id, Order_detail od)
        {
            Order_MasterRepository omr = new Order_MasterRepository();
            List<Order_Master> l = omr.GetAll();
            ViewData["l"] = l;

            Food_masterRepository fmr = new Food_masterRepository();
            List<Food_master> l1 = fmr.GetAll();
            ViewData["l1"] = l1;
            try
            {
                int x = odr.Update(od);
                if (x > 0)
                    return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
            return View();
        }

        // GET: Order_detailController/Delete/5
        public ActionResult Delete(int id)
        {
            od = odr.GetById(id);
            return View(od);
        }

        // POST: Order_detailController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                int x = odr.Delete(id);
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

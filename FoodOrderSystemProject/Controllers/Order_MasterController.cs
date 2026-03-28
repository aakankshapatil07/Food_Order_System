using FoodOrderSystemProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrderSystemProject.Controllers
{
    public class Order_MasterController : Controller
    {
        // GET: Order_MasterController
        Order_Master om = new Order_Master();
        Order_MasterRepository omr = new Order_MasterRepository();
        public ActionResult Index()
        {
            List<Order_Master> Order_Masterlist = omr.GetAll();
            return View(Order_Masterlist);
        }

        // GET: Order_MasterController/Details/5
        public ActionResult Details(int id)
        {
            om = omr.GetById(id);
            return View(om);
        }

        // GET: Order_MasterController/Create
        public ActionResult Create()
        {
            CustomerRepository cr = new CustomerRepository();
            List<Customer> l = cr.GetAll();
            ViewData["l"] = l;
            return View();
        }

        // POST: Order_MasterController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Order_Master om)
        {
            CustomerRepository cr = new CustomerRepository();
            List<Customer> l = cr.GetAll();
            ViewData["l"] = l;
            try
            {
                int x = omr.Insert(om);
                if (x > 0)
                    return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
            return View();
        }

        // GET: Order_MasterController/Edit/5
        public ActionResult Edit(int id)
        {
            om = omr.GetById(id);
            CustomerRepository cr = new CustomerRepository();
            List<Customer> l = cr.GetAll();
            ViewData["l"] = l;
            return View(om);
        }

        // POST: Order_MasterController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int Order_id, Order_Master om)
        {
            CustomerRepository cr = new CustomerRepository();
            List<Customer> l = cr.GetAll();
            ViewData["l"] = l;

           try
            {
                int x = omr.Update(om);
                if (x > 0)
                    return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
            return View();
        }

        // GET: Order_MasterController/Delete/5
        public ActionResult Delete(int id)
        {
            om = omr.GetById(id);
            return View(om);
        }

        // POST: Order_MasterController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                int x = omr.Delete(id);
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

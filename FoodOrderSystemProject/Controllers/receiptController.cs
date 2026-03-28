using FoodOrderSystemProject.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace FoodOrderSystemProject.Controllers
{
    public class receiptController : Controller
    {

        // GET: receiptController
        receipt r = new receipt();
        receiptRepository rr = new receiptRepository();
        public ActionResult Index()
        {
            List<receipt> receiptlist = rr.GetAll();
            return View(receiptlist);
        }

        // GET: receiptController/Details/5
        public ActionResult Details(int id)
        {
            r = rr.GetById(id);
            return View(r);
        }

        // GET: receiptController/Create        
        public IActionResult Create()
        {
           var receiptJson = TempData["Receipt"] as string;

            if (receiptJson == null)
            {
                TempData["ErrorMessage"] = "No receipt data found.";
                return RedirectToAction("ViewCart", "Search");
            }

            var receipt = JsonConvert.DeserializeObject<receipt>(receiptJson);

            if (receipt != null && receipt.Order_id > 0)
            {
                return View(receipt);
            }

            TempData["ErrorMessage"] = "Order ID is missing.";
            return RedirectToAction("ViewCart", "Search");
            if (receipt == null || receipt.Order_id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid receipt data.";
                return RedirectToAction("ViewCart", "Search");
            }
            return View(receipt);         
        }

        // POST: receiptController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(receipt receipt)
        {


            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid receipt data.";
                return View(receipt);
            }

            var receiptRepository = new receiptRepository();

            int result = receiptRepository.Insert(receipt);

            if (result > 0)
            {
                TempData["Message"] = "Receipt created successfully!";
                HttpContext.Session.Remove("Cart");
                return RedirectToAction("ViewCart", "Search");
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to create receipt.";
                return View(receipt);
            }
        }

        // GET: receiptController/Edit/5
        public ActionResult Edit(int id)
        {
            r = rr.GetById(id);
            Order_MasterRepository omr = new Order_MasterRepository();
            List<Order_Master> l = omr.GetAll();
            ViewData["l"] = l;
            return View(r);
        }

        // POST: receiptController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int rec_id, receipt r)
        {
            Order_MasterRepository omr = new Order_MasterRepository();
            List<Order_Master> l = omr.GetAll();
            ViewData["l"] = l;
            try
            {
                int x = rr.Update(r);
                if (x > 0)
                    return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
            return View();
        }

        // GET: receiptController/Delete/5
        public ActionResult Delete(int id)
        {
            r = rr.GetById(id);
            return View(r);
        }

        // POST: receiptController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                int x = rr.Delete(id);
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

using FoodOrderSystemProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrderSystemProject.Controllers
{
    public class DatewiseReportController : Controller
    {
        Order_MasterRepository omr = new Order_MasterRepository();
        public IActionResult OrdermasterwiseDateView()
        {
            return View();
        }

        [HttpPost]
        public IActionResult OrdermasterwiseDateView(IFormCollection f)
        {
            string fdate, tdate;
            fdate = Convert.ToString(f["d1"]);
            tdate = Convert.ToString(f["d2"]);
            List<dynamic> list = omr.DatewiseOrder_Master(fdate, tdate);
            ViewData["data"] = list;
            return View();
        }

        receiptRepository rr = new receiptRepository();
        public IActionResult receiptwiseDateView()
        {
            return View();
        }

        [HttpPost]
        public IActionResult receiptwiseDateView(IFormCollection f)
        {
            string fdate, tdate;
            fdate = Convert.ToString(f["d1"]);
            tdate = Convert.ToString(f["d2"]);
            List<dynamic> list = rr.Datewisereceipt(fdate, tdate);
            ViewData["data"] = list;
            return View();
        }
    }
}

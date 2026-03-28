using FoodOrderSystemProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrderSystemProject.Controllers
{
    public class CustomerLoginController : Controller
    {
        public IActionResult CustomerLoginView()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CustomerLoginView(IFormCollection f)
        {
            string cust_email, cust_pass;
            cust_email = Convert.ToString(f["t1"]);
            cust_pass = Convert.ToString(f["t2"]);
            CustomerRepository cr = new CustomerRepository();
            bool x = cr.Checkcustomerlogin(cust_email, cust_pass);

            if (x==true)
            {
                int cid = cr.Show(cust_email,cust_pass);
                HttpContext.Session.SetInt32("cid", cid);

                return RedirectToAction("CustomerDashboard", "Customer");
               // return RedirectToAction("SearchView", "Search");
            }
            else
            {
                ViewData["data"] = "Login unsuccessful";

            }

            return View();
        }
    }
}

   
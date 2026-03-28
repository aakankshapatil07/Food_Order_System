using Microsoft.AspNetCore.Mvc;

namespace FoodOrderSystemProject.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult AdminDashboard()
        {
            return View();
        }

        public IActionResult AdminLoginView()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AdminLoginView(IFormCollection f)
        {
            string u, p;
            u = Convert.ToString(f["t1"]);
            p = Convert.ToString(f["t2"]);
            if (u == "Admin" && p == "Admin@123")
            {
                //ViewData["data"] = "Login Successful";
                return RedirectToAction("AdminDashboard", "Admin");
            }
            else
            {
                ViewData["data"] = "Login unsuccessful";

            }
            return View();
        }
        [HttpGet]
        public ActionResult HomePage()
        {
            return View();
        }
        [HttpPost]
        public ActionResult HomePage(IFormCollection f)
        {

            return View();
        }




    }
}

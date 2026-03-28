using FoodOrderSystemProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace FoodOrderSystemProject.Controllers
{
    public class ListReportController : Controller
    {
        public IActionResult Food_catListView()
        {
            Food_catRepository fcr = new Food_catRepository();
            SqlDataReader dr = fcr.Food_catList();
            ViewData["dr"] = dr;
            return View();
        }

        public IActionResult Food_masterListView()
        {
            Food_masterRepository fmr = new Food_masterRepository();
            SqlDataReader dr = fmr.Food_masterList();
            ViewData["dr"] = dr;
            return View();
        }

        public IActionResult Order_MasterListView()
        {
            Order_MasterRepository omr = new Order_MasterRepository();
            SqlDataReader dr = omr.Order_MasterList();
            ViewData["dr"] = dr;
            return View();
        }

        public IActionResult Order_detailListView()
        {
            Order_detailRepository odr = new Order_detailRepository();
            SqlDataReader dr = odr.Order_detailList();
            ViewData["dr"] = dr;
            return View();
        }

        public IActionResult receiptListView()
        {
            receiptRepository rr = new receiptRepository();
            SqlDataReader dr = rr.receiptList();
            ViewData["dr"] = dr;
            return View();
        }

        public IActionResult CustomerListView()
        {
            CustomerRepository cr = new CustomerRepository();
            SqlDataReader dr = cr.CustomerList();
            ViewData["dr"] = dr;
            return View();
        }    
    }
}

using FoodOrderSystemProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrderSystemProject.Controllers
{
    public class DynamicReportController : Controller
    {

        Food_masterRepository fmr = new Food_masterRepository();
        Food_catRepository fcr = new Food_catRepository();

        public List<Food_cat> fclist = new List<Food_cat>();
        public IActionResult Food_catwiseFood_master()
        {
            fclist = fcr.GetAll();
            ViewData["fclist"] = fclist;
            return View();
        }

        [HttpPost]
        public IActionResult Food_catwiseFood_master(IFormCollection f)
        {
            fclist = fcr.GetAll();
            ViewData["fclist"] = fclist;
            int id = Convert.ToInt32(f["cat_id"]);
            List<dynamic> list = fmr.foodcategorywisefoodmaster(id);
            ViewData["fmlist"] = list;
            return View();
        }



        Order_MasterRepository omr = new Order_MasterRepository();
        CustomerRepository cr = new CustomerRepository();
        public List<Customer> clist = new List<Customer>();
        public IActionResult CustomerwiseOrder_Master()
        {
            clist = cr.GetAll();
            ViewData["clist"] = clist;
            return View();
        }

        [HttpPost]
        public IActionResult CustomerwiseOrder_Master(IFormCollection f)
        {
            clist = cr.GetAll();
            ViewData["clist"] = clist;
            int id = Convert.ToInt32(f["cust_id"]);
            List<dynamic> list = omr.customerwiseordermaster(id);
            ViewData["omlist"] = list;
            return View();
        }



        receiptRepository RR = new receiptRepository();
        Order_MasterRepository OMR = new Order_MasterRepository();
        public List<Order_Master> OMlist = new List<Order_Master>();
        public IActionResult Order_Masterwisereceipt()
        {
            OMlist = OMR.GetAll();
            ViewData["OMlist"] = OMlist;
            return View();
        }

        [HttpPost]
        public IActionResult Order_Masterwisereceipt(IFormCollection f)
        {
            OMlist = OMR.GetAll();
            ViewData["OMlist"] = OMlist;
            int id = Convert.ToInt32(f["Order_id"]);
            List<dynamic> list = RR.ordermasterwisereceipt(id);
            ViewData["Rlist"] = list;
            return View();
        }



            Order_detailRepository odR = new Order_detailRepository();
            Order_MasterRepository omR = new Order_MasterRepository();


            public List<Order_Master> mlist = new List<Order_Master>();
            public IActionResult Order_MasterwiseOrder_detail()
            {
                mlist = omR.GetAll();
                ViewData["mlist"] = mlist;
                return View();
            }

            [HttpPost]
            public IActionResult Order_MasterwiseOrder_detail(IFormCollection f)
            {
            mlist = omR.GetAll();
            ViewData["mlist"] = mlist;
            int id = Convert.ToInt32(f["Order_id"]);
                List<dynamic> list = odR.ordermasterwiseorderdetail(id);
                ViewData["odlist"] = list;
                return View();
            }


            Food_masterRepository fmR = new Food_masterRepository();

            public List<Food_master> fmlist = new List<Food_master>();
            public IActionResult Food_masterwiseOrder_detail()
            {
                fmlist = fmR.GetAll();
                ViewData["fmlist"] = fmlist;
                return View();
            }

            [HttpPost]
            public IActionResult Food_masterwiseOrder_detail(IFormCollection f)
            {
            fmlist = fmR.GetAll();
            ViewData["fmlist"] = fmlist;            
            int id = Convert.ToInt32(f["food_id"]);
                List<dynamic> listn = odR.foodmasterwiseorderdetail(id);
                ViewData["odlist"] = listn;
                return View();
            }
        }
    }



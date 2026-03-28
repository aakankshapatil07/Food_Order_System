using FoodOrderSystemProject.Models;
using Microsoft.AspNetCore.Mvc;
using FoodOrderSystemProject.Helpers;
using Microsoft.Data.SqlClient;


namespace FoodOrderSystemProject.Controllers
{
    public class SearchController : Controller
    {
        private readonly string _connectionString = "Data Source=DESKTOP-3CDLB9B\\SQLEXPRESS;Initial Catalog=FoodOrderSystemDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        private List<Food_master> foods = new List<Food_master>();
        public List<dynamic> cartdata = new List<dynamic>();

        Food_masterRepository fmR = new Food_masterRepository();
        Food_catRepository fcR = new Food_catRepository();

        // GET: Search       
        public IActionResult SearchView(int? id)
        {
            if (id.HasValue)
            {
                Food_master food = fmR.GetById(id.Value);
                if (food == null)
                {
                    return NotFound();
                }
                return View("FoodDetails", food);
            }
            List<Food_master> Food_mlist = fmR.GetAll();
            ViewData["Food_mlist"] = Food_mlist;
            return View(Food_mlist);
        }

        public IActionResult FoodDetails(int id)
        {
            Food_master food = fmR.GetById(id);
            if (food == null)
            {
                return NotFound();
            }
            return View(food);
        }

        Food_masterRepository fmr = new Food_masterRepository();
        Food_catRepository fcr = new Food_catRepository();

        public List<Food_cat> fclist = new List<Food_cat>();
        public IActionResult SearchbyFood_cat()
        {
            fclist = fcr.GetAll();
            ViewData["fclist"] = fclist;
            return View();
        }

        [HttpPost]
        public IActionResult SearchbyFood_cat(IFormCollection f)
        {
            fclist = fcr.GetAll();
            ViewData["fclist"] = fclist;
            int id = Convert.ToInt32(f["cat_id"]);
            List<dynamic> list = fmr.foodcategorywisefoodmaster(id);
            ViewData["fmlist"] = list;
            return View();
        }

        Food_masterRepository FMR = new Food_masterRepository();
        // GET: Search/InfodisplaybyFood_master/5

        public ActionResult InfodisplaybyFood_master(int id)
        {
             HttpContext.Session.SetInt32("fid", id);

            Food_master food = FMR.GetById(id);

            if (food == null)
            {
                return NotFound();
            }
            return View(food);
        }

        Food_masterRepository fmr1 = new Food_masterRepository();

        [HttpPost]
        public IActionResult AddToCart(int food_id, int quantity)
        {
            int q = Convert.ToInt32(Request.Form["quantity"]);
            var food = fmr1.GetById(food_id);
            if (food == null)
            {
                return NotFound();
            }

            var cart = HttpContext.Session.GetObjectFromJson<List<Food_master>>("Cart") ?? new List<Food_master>();
            var existingItem = cart.FirstOrDefault(item => item.food_id == food_id);
            if (existingItem != null)
            {
                existingItem.qty += q;
            }
            else
            {
                cart.Add(new Food_master
                {
                    food_id = food_id,
                    food_nm = food.food_nm,
                    rate = food.rate,
                    qty = q
                });               
            }

            HttpContext.Session.SetInt32("foid",food_id);
            HttpContext.Session.SetInt32("rate",food.rate);
            HttpContext.Session.SetInt32("qty",q);  
            HttpContext.Session.SetObjectAsJson("Cart", cart);
            return RedirectToAction("ViewCart");
        }

        public IActionResult ViewCart()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<Food_master>>("Cart") ?? new List<Food_master>();
            cartdata.Add(cart);
            return View(cart);
        }


        [HttpPost]
        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove("Cart");

            return RedirectToAction("ViewCart");
        }

        private Order_MasterRepository omr;

        public SearchController()
        {
            omr = new Order_MasterRepository(); 
        }

        [HttpPost]
        public IActionResult Checkout()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<Food_master>>("Cart") ?? new List<Food_master>();

            if (!cart.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty.";
                return RedirectToAction("ViewCart");
            }

            int totalAmount = cart.Sum(item => item.qty * item.rate);
            float gst = totalAmount * 0.10f; 
            float grandTotal = totalAmount + gst;

            int customerId = HttpContext.Session.GetInt32("cid") ?? 0;
            if (customerId == 0)
            {
                TempData["ErrorMessage"] = "Customer not found.";
                return RedirectToAction("ViewCart");
            }

            int orderId = GetNextOrderIdFromDatabase();

            Order_Master newOrder = new Order_Master
            {
                Order_id = orderId,
                cust_id = customerId,
                date = DateTime.Now,
                total = totalAmount,
                gst = gst,
                grandtot = grandTotal
            };

            Order_MasterRepository orderRepo = new Order_MasterRepository();
            if (orderRepo.Insert(newOrder) <= 0)
            {
                TempData["ErrorMessage"] = "Failed to create order.";
                return RedirectToAction("ViewCart");
            }

            Order_detailRepository detailRepo = new Order_detailRepository();
            bool hasErrors = false;
            foreach (var food in cart)
            {
                Order_detail newOrderDetail = new Order_detail
                {
                    Order_det_id = GetNextOrderdIdFromDatabase(),
                    Order_id = orderId,
                    food_id = food.food_id,
                    rate = food.rate,
                    qty = food.qty,
                    amt = food.qty * food.rate
                };

                if (detailRepo.Insert(newOrderDetail) <= 0)
                {
                    hasErrors = true;
                    TempData["ErrorMessage"] = $"Failed to insert order detail for food ID {food.food_id}.";
                }
            }
            receiptRepository rep = new receiptRepository();
            receipt r = new receipt();
            r.rec_id = GetNextReceiptIdFromDatabase();
            r.Order_id = orderId;
            r.rec_date=DateTime.Now;
            int tot = cart.Sum(item => item.qty * item.rate);
            r.cart_amt = tot;
            int res = rep.Insert(r);
            HttpContext.Session.SetInt32("ordid",orderId);
            if(res>0)
            {

                return RedirectToAction("Invoice","Search");
            }
            if (hasErrors)
            {
                TempData["ErrorMessage"] += " Some items were not processed.";
            }

            HttpContext.Session.Remove("Cart");

            return RedirectToAction("Index", "receipt");
        }
               
        private int GetNextOrderIdFromDatabase()
        {
            int orderId = 1;  
            var query = "SELECT MAX(Order_id) FROM Order_Master";  
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                var result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    orderId = Convert.ToInt32(result) + 1; 
                }
                else
                {
                    orderId = 1;  
                }
            }
            return orderId;
        }


        private int GetNextOrderdIdFromDatabase()
        {
            int order_det_id = 1; 
            var query = "SELECT MAX(Order_det_id) FROM Order_detail"; 

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                var result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    order_det_id = Convert.ToInt32(result) + 1;  
                }
                else
                {
                    order_det_id = 1; 
                }
            }
            return order_det_id;
        }

        private int GetNextReceiptIdFromDatabase()
        {
                        
            int receiptId = 1; 
            var query = "SELECT MAX(rec_id) FROM receipt"; 

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                var result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    receiptId = Convert.ToInt32(result) + 1;
                }
            }
            return receiptId;
        }


        public IActionResult Invoice()
        {
            receiptRepository rr = new receiptRepository();
            int customerId = HttpContext.Session.GetInt32("cid") ?? 0;
            int orderid = HttpContext.Session.GetInt32("ordid") ?? 0;
              SqlDataReader dr = rr.Invoice(customerId,orderid);
            SqlDataReader dr2 = rr.Invoice(customerId,orderid);
            
            if(dr2.Read())
            {
                ViewData["nm"] = dr2[1];
                ViewData["tot"] = dr2[5];
            }
            ViewData["data"] = dr;

            return View();
        }
    }
}
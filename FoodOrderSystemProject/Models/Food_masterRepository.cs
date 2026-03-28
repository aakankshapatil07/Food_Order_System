using Microsoft.Data.SqlClient;

namespace FoodOrderSystemProject.Models
{
    public class Food_masterRepository : IFood_masterRepository
    {
        SqlConnection cn;
        SqlCommand cmd;
        SqlDataReader dr;
        public void openConnection()
        {
            cn = new SqlConnection();
            cn.ConnectionString = "Data Source=DESKTOP-3CDLB9B\\SQLEXPRESS;Initial Catalog=FoodOrderSystemDB;Integrated Security=True;TrustServerCertificate=True";
            cn.Open();
        }

        public int Delete(int food_id)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "delete from Food_master where food_id=@food_id";
            cmd.Parameters.AddWithValue("@food_id", food_id);
            int x = cmd.ExecuteNonQuery();
            return x;
        }

        public List<Food_master> GetAll()
        {
            openConnection();
            List<Food_master> list = new List<Food_master>();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from Food_master";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Food_master fm = new Food_master();
                fm.food_id = Convert.ToInt32(dr[0]);
                fm.cat_id = Convert.ToInt32(dr[1]);
                fm.food_nm = Convert.ToString(dr[2]);
                fm.food_type = Convert.ToString(dr[3]);
                fm.rate = Convert.ToInt32(dr[4]);
                fm.qty = Convert.ToInt32(dr[5]);
                fm.ingredients = Convert.ToString(dr[6]);
                fm.photo = Convert.ToString(dr[7]);
                list.Add(fm);
            }
            return list;
        }

        public Food_master GetById(int food_id)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from Food_master where food_id=@food_id";
            cmd.Parameters.AddWithValue("@food_id", food_id);
            dr = cmd.ExecuteReader();
            Food_master fm = new Food_master();
            while (dr.Read())
            {
                fm.food_id = Convert.ToInt32(dr[0]);
                fm.cat_id = Convert.ToInt32(dr[1]);
                fm.food_nm = Convert.ToString(dr[2]);
                fm.food_type = Convert.ToString(dr[3]);
                fm.rate = Convert.ToInt32(dr[4]);
                fm.qty = Convert.ToInt32(dr[5]);
                fm.ingredients = Convert.ToString(dr[6]);
                fm.photo = Convert.ToString(dr[7]);
            }
            return fm;
        }

        public int Insert(Food_master fm)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "insert into Food_master values(@food_id, @cat_id, @food_nm, @food_type, @rate, @qty, @ingredients, @photo)";
            cmd.Parameters.AddWithValue("@food_id", fm.food_id);
            cmd.Parameters.AddWithValue("@cat_id", fm.cat_id);
            cmd.Parameters.AddWithValue("@food_nm", fm.food_nm);
            cmd.Parameters.AddWithValue("@food_type", fm.food_type);
            cmd.Parameters.AddWithValue("@rate", fm.rate);
            cmd.Parameters.AddWithValue("@qty", fm.qty);
            cmd.Parameters.AddWithValue("@ingredients", fm.ingredients);
            cmd.Parameters.AddWithValue("@photo", fm.photo);
            int x = cmd.ExecuteNonQuery();
            return x;
        }

        public int Update(Food_master fm)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "update Food_master set cat_id=@cat_id, food_nm=@food_nm, food_type=@food_type, rate=@rate, qty=@qty, ingredients=@ingredients, photo=@photo where food_id=@food_id";
            cmd.Parameters.AddWithValue("@food_id", fm.food_id);
            cmd.Parameters.AddWithValue("@cat_id", fm.cat_id);
            cmd.Parameters.AddWithValue("@food_nm", fm.food_nm);
            cmd.Parameters.AddWithValue("@food_type", fm.food_type);
            cmd.Parameters.AddWithValue("@rate", fm.rate);
            cmd.Parameters.AddWithValue("@qty", fm.qty);
            cmd.Parameters.AddWithValue("@ingredients", fm.ingredients);
            cmd.Parameters.AddWithValue("@photo", fm.photo);
            int x = cmd.ExecuteNonQuery();
            return x;
        }

        public SqlDataReader Food_masterList()
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from Food_master";
            dr = cmd.ExecuteReader();
            return (dr);
        }

        public List<dynamic> foodcategorywisefoodmaster(int id)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select food_id, Food_cat.cat_nm, food_nm, food_type, Food_master.rate, Food_master.qty, ingredients, photo from Food_master, Food_cat where Food_cat.cat_id=Food_master.cat_id and Food_master.cat_id=" + id;
            dr = cmd.ExecuteReader();
            var list = new List<dynamic>();
            while (dr.Read())
            {
                var ele = new
                {

                    food_id = Convert.ToInt32(dr[0]),
                    cat_nm = Convert.ToString(dr[1]),
                    food_nm = Convert.ToString(dr[2]),
                    food_type = Convert.ToString(dr[3]),
                    rate = Convert.ToInt32(dr[4]),
                    qty = Convert.ToInt32(dr[5]),
                    ingredients = Convert.ToString(dr[6]),
                    photo = Convert.ToString(dr[7])

                };
                list.Add(ele);
            }
            return list;
        }

    }
}

   
using Microsoft.Data.SqlClient;

namespace FoodOrderSystemProject.Models
{
    public class Food_catRepository : IFood_catRepository
    {
        SqlConnection cn;
        SqlCommand cmd;
        SqlDataReader dr;
        public void openConnection()
        {
            cn = new SqlConnection();
            cn.ConnectionString = "Data Source=DESKTOP-3CDLB9B\\SQLEXPRESS;Initial Catalog=FoodOrderSystemDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
            cn.Open();
        }
        public int Delete(int cat_id)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "delete from Food_cat where cat_id=@cat_id";
            cmd.Parameters.AddWithValue("@cat_id", cat_id);
            int x = cmd.ExecuteNonQuery();
            return x;
        }

        public List<Food_cat> GetAll()
        {
            openConnection();
            List<Food_cat> list = new List<Food_cat>();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from Food_cat";
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Food_cat fc = new Food_cat();
                fc.cat_id = Convert.ToInt32(dr[0]);
                fc.cat_nm = Convert.ToString(dr[1]);

                list.Add(fc);
            }
            return list;
        }

        public Food_cat GetById(int cat_id)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from Food_cat where cat_id=@cat_id";
            cmd.Parameters.AddWithValue("@cat_id", cat_id);
            dr = cmd.ExecuteReader();
            Food_cat fc = new Food_cat();
            while (dr.Read())
            {
                fc.cat_id = Convert.ToInt32(dr[0]);
                fc.cat_nm = Convert.ToString(dr[1]);
            }
            return fc;
        }

        public int Insert(Food_cat fc)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "insert into Food_cat values(@cat_id, @cat_nm)";
            cmd.Parameters.AddWithValue("@cat_id", fc.cat_id);
            cmd.Parameters.AddWithValue("@cat_nm", fc.cat_nm);
            int x = cmd.ExecuteNonQuery();
            return x;
        }

        public int Update(Food_cat fc)
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "update Food_cat set cat_nm=@cat_nm where cat_id=@cat_id";
            cmd.Parameters.AddWithValue("@cat_id", fc.cat_id);
            cmd.Parameters.AddWithValue("@cat_nm", fc.cat_nm);
            int x = cmd.ExecuteNonQuery();
            return x;
        }

        public SqlDataReader Food_catList()
        {
            openConnection();
            cmd = new SqlCommand();
            cmd.Connection = cn;
            cmd.CommandText = "select * from Food_cat";
            dr = cmd.ExecuteReader();
            return (dr);
        }
        public List<Food_cat> GetAllCategories()
        {
            openConnection();
            List<Food_cat> categories = new List<Food_cat>();
            var query = "select * from Food_cat"; 
            var command = new SqlCommand(query);

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    categories.Add(new Food_cat
                    {
                        cat_id = Convert.ToInt32(reader["CatId"]),
                        cat_nm = reader["CatName"].ToString()
                    });
                }
            }
            return categories;
        }
    }
}



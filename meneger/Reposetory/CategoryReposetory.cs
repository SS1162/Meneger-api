using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq.Expressions;
using System.Reflection.Emit;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Entities;
namespace Reposetory
{
    public class CategoryReposetory
    {
        string Data_Source = "Data Source=DESKTOP-R5RADSP;Initial Catalog=MyShop330683525;Integrated Security=True;Trust Server Certificate=True";


        public string SetCategory(string categoryName)
        {
            string queryString = " INSERT INTO Category (CategoryName)" +
                "VALUES (@name)";
            using (SqlConnection connection = new SqlConnection(Data_Source))
            {
                SqlCommand command = new SqlCommand(queryString, connection);
                command.Parameters.Add("@name", SqlDbType.VarChar, 100).Value= categoryName;
                connection.Open();
                try
                {
                    int secseed=(Int32)command.ExecuteNonQuery();
                    if (secseed == 0) {
                        return "adding failed";
                    }
                }
                catch(Exception ex){
                    return ex.Message;
                }
                return "adding secseed";
            }
        }
        public List<Category>? GetCategorys()
        {
            using (SqlConnection connection = new SqlConnection(Data_Source)) { 
                string queryString = " SELECT * FROM Category";
            SqlCommand command = new SqlCommand(queryString, connection);
                connection.Open();
               SqlDataReader reader= command.ExecuteReader();
                if (reader.HasRows)
                {
                    List< Category > resulte=new List<Category> ();
                    while(reader.Read())
                    {
                        Category tempForList = new Category();
                        tempForList.CategoryID = reader.GetInt16(0);
                        tempForList.CategoryName=reader.GetString(1);
                        resulte.Add(tempForList);
                    }
                    reader.Close();
                    return resulte;
                }
                else
                {
                    reader.Close();
                    return null;
                }
            }
        }

    }
}

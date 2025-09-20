using TMS_Project.Models;
using MySql.Data.MySqlClient;
namespace TMS_Project.Data
{
    public class RegistrationDAL
    {
        private readonly string connectionString;

        public RegistrationDAL(string connectionString) 
        {
            this.connectionString = connectionString;
        }
        public void RegisterUser(User user)
        {

            MySqlConnection con = new MySqlConnection(connectionString);
            con.Open();
            string query = "INSERT into User (First_name ,Last_name,Email,Mobile,DOB,Passwords , RoleId) Values (@First_Name ,@Last_name ,@Email ,@Mobile , @DOB , @Passwords , @RoleId)";
            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@First_Name", user.First_Name);
            cmd.Parameters.AddWithValue("@Last_Name", user.Last_Name);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Mobile", user.Mobile);
            cmd.Parameters.AddWithValue("@DOB", user.DOB);
            cmd.Parameters.AddWithValue("@Passwords", user.Passwords);
            cmd.Parameters.AddWithValue("@RoleId", user.RoleId);
            cmd.ExecuteNonQuery();
        }
    }
}

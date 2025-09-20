using TMS_Project.Models;
using MySql.Data.MySqlClient;
namespace TMS_Project.Data
{
    public class RoleDAL
    {
        private readonly string connectionString;

        public RoleDAL(string connectionString)
        {
            this.connectionString = connectionString;
        }
        public List<Role> GetRoles()
        {
            var roles = new List<Role>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, Name FROM MasterUserRole where Id = 98 or Id = 99"; 
                MySqlCommand cmd = new MySqlCommand(query, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        roles.Add(new Role
                        {
                            Id = reader.GetInt32("Id"),
                            Name = reader.GetString("Name")
                        });
                    }
                }
            }
            return roles;
        }
        public List<Role> GetAdminRoles()
        {
            var roles = new List<Role>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, Name FROM MasterUserRole where Id = 1";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        roles.Add(new Role
                        {
                            Id = reader.GetInt32("Id"),
                            Name = reader.GetString("Name")
                        });
                    }
                }
            }
            return roles;
        }

    }
}

using TMS_Project.Models;
using MySql.Data.MySqlClient;
namespace TMS_Project.Data
{
    public class StatusDAL
    {
        private readonly string connectionString;

        public StatusDAL(string connectionString) {
            this.connectionString = connectionString;
        }
        public List<Status> GetRoles()
        {
            var roles = new List<Status>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, Name FROM MasterStatus";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        roles.Add(new Status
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

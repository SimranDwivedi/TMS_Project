using TMS_Project.Models;
using MySql.Data.MySqlClient;
namespace TMS_Project.Data
{
    public class PriorityDAL
    {
        private readonly string connectionString;

        public PriorityDAL(string connectionString)
        {
            this.connectionString = connectionString;
        }
        public List<Priority> GetPriority()
        {
            var roles = new List<Priority>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, Name FROM MasterPriority";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        roles.Add(new Priority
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

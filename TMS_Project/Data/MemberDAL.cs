using MySql.Data.MySqlClient;
using TMS_Project.Models;

namespace TMS_Project.Data
{
    public class MemberDAL
    {
        private readonly string connectionstring;

        public MemberDAL(string connectionstring)
        {
            this.connectionstring = connectionstring;
        }
        public List<Tasks> GetAllMembers(int id)
        {
            List<Tasks> users = new List<Tasks>();
            MySqlConnection conn = new MySqlConnection(connectionstring);
            conn.Open();
            string query = "Select Tasks.Id , Tasks.Title , User.First_name as Pleader, Project.Project_Name as ProjectName, Tasks.Description ,MasterStatus.Name as SName, MasterPriority.Name as PName, Tasks.DueDate from Tasks join Project on Tasks.ProjectId=Project.Id join User on Project.UserId=User.Id join MasterStatus on MasterStatus.Id=Tasks.Status join MasterPriority on MasterPriority.Id=Tasks.Priority  where AssignedId = @id";
            MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
            MySqlDataReader reader = cmd.ExecuteReader();
            {
                while (reader.Read())
                {
                    users.Add(new Tasks
                    {
                        Id = reader.IsDBNull(reader.GetOrdinal("ID")) ? 0 : reader.GetInt32("ID"),
                        Title = reader.IsDBNull(reader.GetOrdinal("Title")) ? "N/A" : reader.GetString("Title"),
                        Pleader = reader.IsDBNull(reader.GetOrdinal("Pleader")) ? "N/A" : reader.GetString("Pleader"),
                        ProjectName = reader.IsDBNull(reader.GetOrdinal("ProjectName")) ? "N/A" : reader.GetString("ProjectName"),
                        SName = reader.IsDBNull(reader.GetOrdinal("SName")) ? "N/A" : reader.GetString("SName"),
                        Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? "N/A" : reader.GetString("Description"),
                        PName = reader.IsDBNull(reader.GetOrdinal("PName")) ? "N/A" : reader.GetString("PName"),
                        DueDate = reader.IsDBNull(reader.GetOrdinal("DueDate")) ? DateTime.MinValue : reader.GetDateTime("DueDate"),
                        
                    });

                }
            }
            return users;
        }
        
    }
}

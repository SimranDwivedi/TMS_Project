using TMS_Project.Models;
using MySql.Data.MySqlClient;

namespace TMS_Project.Data
{
    public class ProjectDAL
    {
        private readonly string connectionString;

        public ProjectDAL(string connectionString)
        {
            this.connectionString = connectionString;
        }
        public List<Project> GetAllUsers()
        {
            List<Project> users = new List<Project>();
            MySqlConnection conn = new MySqlConnection(connectionString);
            {
                conn.Open();
                string query = " Select Project.Id , Project_Name ,Description , Expected_Deadline , User.First_Name ,MasterStatus.Name as SName, MasterPriority.Name as PName from Project join User on Project.UserId=User.Id join MasterStatus on Project.Status=MasterStatus.Id join MasterPriority on Project.Priority=MasterPriority.Id  ";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();
                {
                    while (reader.Read())
                    {
                        users.Add(new Project
                        {
                            Id = reader.IsDBNull(reader.GetOrdinal("ID")) ? 0 : reader.GetInt32("ID"),
                            Project_Name = reader.IsDBNull(reader.GetOrdinal("Project_Name")) ? "" : reader.GetString("Project_Name"),
                            Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? "" : reader.GetString("Description"),
                            
                            Expected_Deadline = reader.IsDBNull(reader.GetOrdinal("Expected_Deadline")) ? DateTime.MinValue : reader.GetDateTime("Expected_Deadline"),
                            //UserId = reader.IsDBNull(reader.GetOrdinal("UserId")) ? 0 : reader.GetInt32("UserId"),
                            First_Name=reader.IsDBNull(reader.GetOrdinal("First_Name"))?"":reader.GetString("First_Name"),
                            //Status = reader.IsDBNull(reader.GetOrdinal("Status")) ? 0 : reader.GetInt32("Status"),
                            SName = reader.IsDBNull(reader.GetOrdinal("SName")) ? "" : reader.GetString("SName"),
                            PName = reader.IsDBNull(reader.GetOrdinal("PName")) ? "" : reader.GetString("PName"),

                            //Priority = reader.IsDBNull(reader.GetOrdinal("Priority")) ? 0 : reader.GetInt32("Priority"),

                            
                        });

                    }
                }
                return users;
            }
        }
        public void AddProjects(Project project)
        {

            MySqlConnection con = new MySqlConnection(connectionString);
            con.Open();
            string query = "INSERT into Project (Project_Name ,Description,Expected_Deadline,UserId,Status,Priority ) Values (@Project_Name ,@Description,@Expected_Deadline ,@UserId , @Status, @Priority)";
            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Project_Name", project.Project_Name);
            cmd.Parameters.AddWithValue("@Description", project.Description);
            cmd.Parameters.AddWithValue("@Expected_Deadline", project.Expected_Deadline);
            cmd.Parameters.AddWithValue("@UserId", project.UserId);
            cmd.Parameters.AddWithValue("@Status", project.Status);
            cmd.Parameters.AddWithValue("@Priority", project.Priority);
            cmd.ExecuteNonQuery();
        }
        public Project GetById(int id)
        {
            Project project = null;
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id , Project_Name ,Description , Expected_Deadline , UserId , Status , Priority from Project  WHERE Project.Id=@Id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        project = new Project
                        {
                            Id = reader.GetInt32("Id"),
                            Project_Name = reader["Project_Name"].ToString(),
                            Description = reader["Description"].ToString(),
                            Expected_Deadline = reader.GetDateTime("Expected_Deadline"),
                            
                            UserId = reader.GetInt32("UserId"),
                            Status = reader.GetInt32("Status"),
                            Priority = reader.GetInt32("Priority")
                        };
                    }
                }

            }
            return project;
        }
        public void UpdateProject(Project project)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string selectQuery = "SELECT * FROM Project WHERE Id = @Id";
                MySqlCommand selectCmd = new MySqlCommand(selectQuery, conn);
                selectCmd.Parameters.AddWithValue("@Id", project.Id);

                MySqlDataReader reader = selectCmd.ExecuteReader();
                Project existingUser = null;

                if (reader.Read())
                {
                    existingUser = new Project
                    {
                        Id = reader.GetInt32("Id"),
                        Project_Name = reader["Project_Name"].ToString(),
                        Description = reader["Description"].ToString(),
                        Expected_Deadline = reader.GetDateTime("Expected_Deadline"),
                        UserId = Convert.ToInt32(reader["UserId"]),
                        Status = Convert.ToInt32(reader["Status"]),
                        Priority = Convert.ToInt32(reader["Priority"])
                    };
                }
                reader.Close();

                if (existingUser == null) return;

                existingUser.Project_Name = string.IsNullOrEmpty(project.Project_Name) ? existingUser.Project_Name : project.Project_Name;
                existingUser.Description = string.IsNullOrEmpty(project.Description) ? existingUser.Description : project.Description;
                existingUser.Expected_Deadline = project.Expected_Deadline == DateTime.MinValue ? existingUser.Expected_Deadline : project.Expected_Deadline;
                existingUser.UserId = project.UserId == 0 ? existingUser.UserId : project.UserId;
                existingUser.Status = project.Status == 0 ? existingUser.Status : project.Status;

                existingUser.Priority = project.Priority == 0 ? existingUser.Priority : project.Priority;


                string updateQuery = @"UPDATE Project 
                               SET Project_Name=@Project_Name, Description = @Description, Expected_Deadline=@Expected_Deadline, 
                                  UserId=@UserId , Status=@Status , Priority=@Priority
                               WHERE Id=@Id";

                MySqlCommand updateCmd = new MySqlCommand(updateQuery, conn);

                updateCmd.Parameters.AddWithValue("@Project_Name", existingUser.Project_Name);
                updateCmd.Parameters.AddWithValue("@Description", existingUser.Description);
                updateCmd.Parameters.AddWithValue("@Expected_Deadline", existingUser.Expected_Deadline);
                updateCmd.Parameters.AddWithValue("@UserId", existingUser.UserId);
                updateCmd.Parameters.AddWithValue("@Status", existingUser.Status);
                updateCmd.Parameters.AddWithValue("@Priority", existingUser.Priority);
                updateCmd.Parameters.AddWithValue("@Id", existingUser.Id);

                updateCmd.ExecuteNonQuery();
            }
        }
        public void DeleteUser(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Project WHERE Id = @Id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
        public Project GetDetails(int id)
        {
            Project project = null;
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Project.Id , Project_Name ,Description , Expected_Deadline , User.First_Name , Status , Priority from Project join User on User.Id = Project.UserId  WHERE Project.Id=@Id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        project = new Project
                        {
                            Id = reader.GetInt32("Id"),
                            Project_Name = reader["Project_Name"].ToString(),
                            Description = reader["Description"].ToString(),
                            Expected_Deadline = reader.GetDateTime("Expected_Deadline"),

                            First_Name = reader["First_name"].ToString(),
                            Status = reader.GetInt32("Status"),
                            Priority = reader.GetInt32("Priority")
                        };
                    }
                }

            }
            return project;
        }
    }
}

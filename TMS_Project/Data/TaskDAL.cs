using TMS_Project.Models;
using MySql.Data.MySqlClient;

namespace TMS_Project.Data
{
    public class TaskDAL
    {
        private readonly string connectionstring;

        public TaskDAL(string connectionstring)
        {
            this.connectionstring = connectionstring;
        }
        public void AddTask(Tasks task)
        {

            MySqlConnection con = new MySqlConnection(connectionstring);
            con.Open();
            string query = "INSERT into Tasks (Title,ProjectId,AssignedId,Status,Priority ) Values (@Title ,@ProjectId ,@AssignedId , @Status, @Priority)";
            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Title", task.Title);
            cmd.Parameters.AddWithValue("@ProjectId", task.ProjectId);
            cmd.Parameters.AddWithValue("@AssignedId", task.AssignedId);
            cmd.Parameters.AddWithValue("@Status", task.Status);
            cmd.Parameters.AddWithValue("@Priority", task.Priority);
            
            cmd.ExecuteNonQuery();
        }
        public List<Tasks> GetAllTasks()
        {
            List<Tasks> users = new List<Tasks>();
            MySqlConnection conn = new MySqlConnection(connectionstring);
            {
                conn.Open();

                string query = " Select Tasks.Id , Title ,Project.Project_Name as ProjectName , User.First_name as AssignedTo  ,MasterStatus.Name as SName, MasterPriority.Name as PName from Tasks join Project on Tasks.ProjectId= Project.Id join  User on Tasks.AssignedId=User.Id join MasterStatus on Tasks.Status=MasterStatus.Id join MasterPriority on Tasks.Priority=MasterPriority.Id  ";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();
                {
                    while (reader.Read())
                    {
                        users.Add(new Tasks
                        {
                            Id = reader.IsDBNull(reader.GetOrdinal("ID")) ? 0 : reader.GetInt32("ID"),
                            Title = reader.IsDBNull(reader.GetOrdinal("Title")) ? "" : reader.GetString("Title"),
                            AssignedTo = reader.IsDBNull(reader.GetOrdinal("AssignedTo")) ? "" : reader.GetString("AssignedTo"),
                            ProjectName = reader.IsDBNull(reader.GetOrdinal("ProjectName")) ? "" : reader.GetString("ProjectName"),

                            //UserId = reader.IsDBNull(reader.GetOrdinal("UserId")) ? 0 : reader.GetInt32("UserId"),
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

        public List<Tasks> GetTasksByProjectId(int projectId)
        {
            List<Tasks> tasks = new List<Tasks>();
            MySqlConnection conn = new MySqlConnection(connectionstring);
            {
                conn.Open();

                string query = " Select Tasks.Id , Title ,Project.Project_Name as ProjectName , User.First_name as AssignedTo  ,MasterStatus.Name as SName, MasterPriority.Name as PName from Tasks join Project on Tasks.ProjectId= Project.Id join  User on Tasks.AssignedId=User.Id join MasterStatus on Tasks.Status=MasterStatus.Id join MasterPriority on Tasks.Priority=MasterPriority.Id WHERE Tasks.ProjectId = @ProjectId ";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProjectId", projectId);
                MySqlDataReader reader = cmd.ExecuteReader();
                {
                    while (reader.Read())
                    {
                        tasks.Add(new Tasks
                        {
                            Id = reader.IsDBNull(reader.GetOrdinal("ID")) ? 0 : reader.GetInt32("ID"),
                            Title = reader.IsDBNull(reader.GetOrdinal("Title")) ? "" : reader.GetString("Title"),
                            AssignedTo = reader.IsDBNull(reader.GetOrdinal("AssignedTo")) ? "" : reader.GetString("AssignedTo"),
                            ProjectName = reader.IsDBNull(reader.GetOrdinal("ProjectName")) ? "" : reader.GetString("ProjectName"),
                            SName = reader.IsDBNull(reader.GetOrdinal("SName")) ? "" : reader.GetString("SName"),
                            PName = reader.IsDBNull(reader.GetOrdinal("PName")) ? "" : reader.GetString("PName"),
                        });
                    }
                }
                return tasks;
            }

        }
        public void DeleteTasks(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionstring))
            {
                conn.Open();
                string query = "DELETE FROM Tasks WHERE Id = @Id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
        public Tasks GetTaskDetails(int id)
        {
            Tasks? tsk = null;
            using (MySqlConnection con = new MySqlConnection(connectionstring))
            {
                string query = "SELECT * FROM Tasks WHERE Id = @Id";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        tsk = new Tasks
                        {
                            Id= Convert.ToInt32(reader["Id"]),
                            Title = reader["Title"].ToString(),
                            ProjectId = Convert.ToInt32(reader["ProjectId"]),
                            AssignedId = Convert.ToInt32(reader["AssignedId"]),
                            Status = Convert.ToInt32(reader["Status"]),
                            Priority = Convert.ToInt32(reader["Priority"])
                        };
                    }
                }
            }
            return tsk;
        }
        public void UpdateTask(Tasks project)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionstring))
            {
                conn.Open();

                string selectQuery = "SELECT * FROM Tasks WHERE Id = @Id";
                MySqlCommand selectCmd = new MySqlCommand(selectQuery, conn);
                selectCmd.Parameters.AddWithValue("@Id", project.Id);

                MySqlDataReader reader = selectCmd.ExecuteReader();
                Tasks existingUser = null;

                if (reader.Read())
                {
                    existingUser = new Tasks
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Title = reader["Title"].ToString(),
                        ProjectId = Convert.ToInt32(reader["ProjectId"]),
                        AssignedId = Convert.ToInt32(reader["AssignedId"]),
                        Status = Convert.ToInt32(reader["Status"]),
                        Priority = Convert.ToInt32(reader["Priority"])
                    };
                }
                reader.Close();

                if (existingUser == null) return;

                existingUser.Title = string.IsNullOrEmpty(project.Title) ? existingUser.Title : project.Title;
                existingUser.ProjectId = project.ProjectId == 0 ? existingUser.ProjectId : project.ProjectId;
                existingUser.AssignedId = project.AssignedId == 0 ? existingUser.AssignedId : project.AssignedId;

                existingUser.Status = project.Status == 0 ? existingUser.Status : project.Status;

                existingUser.Priority = project.Priority == 0 ? existingUser.Priority : project.Priority;


                string updateQuery = @"UPDATE Tasks 
                               SET Title=@Title, ProjectId=@ProjectId, 
                                  AssignedId=@AssignedId , Status=@Status , Priority=@Priority
                               WHERE Id=@Id";

                MySqlCommand updateCmd = new MySqlCommand(updateQuery, conn);

                updateCmd.Parameters.AddWithValue("@Title", existingUser.Title);
                updateCmd.Parameters.AddWithValue("@ProjectId", existingUser.ProjectId);
                updateCmd.Parameters.AddWithValue("@AssignedId", existingUser.AssignedId);
                updateCmd.Parameters.AddWithValue("@Status", existingUser.Status);
                updateCmd.Parameters.AddWithValue("@Priority", existingUser.Priority);
                updateCmd.Parameters.AddWithValue("@Id", existingUser.Id);

                updateCmd.ExecuteNonQuery();
            }
        }
        public bool UpdateStatus(List<int> taskIds, string status)
        {
            using (var con = new MySqlConnection(connectionstring))
            {
                con.Open();
                foreach (var taskId in taskIds)
                {
                    using (var cmd = new MySqlCommand("UPDATE Tasks SET Status=@status WHERE Id=@id", con))
                    {
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@id", taskId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            return true;
        }
    }
}

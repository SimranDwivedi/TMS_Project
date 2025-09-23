using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System.Data;
using System.Reflection.PortableExecutable;
using TMS_Project.Models;


namespace TMS_Project.Data
{
    public class UserDAL
    {
        private readonly string connectionString;

        public UserDAL(string connectionString)
        {
            this.connectionString = connectionString;
        }
        public List<User> GetAllUsers()
        {
            List<User>  users = new List<User>();
            MySqlConnection conn = new MySqlConnection(connectionString);
            {
                conn.Open();
                string query = " Select User.Id , First_name ,Last_name, Email , Mobile , DOB , Passwords , MasterUserRole.Name from User join MasterUserRole on User.RoleId= MasterUserRole.Id ";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader reader = cmd.ExecuteReader();
                {
                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            Id = reader.IsDBNull(reader.GetOrdinal("ID")) ? 0 : reader.GetInt32("ID"),
                            First_Name = reader.IsDBNull(reader.GetOrdinal("First_name")) ? "N/A" : reader.GetString("First_name"),
                            Last_Name = reader.IsDBNull(reader.GetOrdinal("Last_name")) ? "N/A": reader.GetString("Last_name"),
                            Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? "N/A" : reader.GetString("Email"),
                            Mobile = reader.IsDBNull(reader.GetOrdinal("Mobile")) ? "N/A" : reader.GetString("Mobile"),
                            DOB = reader.IsDBNull(reader.GetOrdinal("DOB")) ? DateTime.MinValue : reader.GetDateTime("DOB"),
                            Passwords = reader.IsDBNull(reader.GetOrdinal("Passwords")) ? "N/A" : reader.GetString("Passwords"),
                            Name = reader.IsDBNull(reader.GetOrdinal("Name")) ? "N/A" : reader.GetString("Name")
                        });

                    }
                }
                return users;
            }
        }
        public void AddUser(User user)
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
        public User Loginx(string Email, string Passwords)
        {
            User user = null;
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, First_name, Last_name, Email, Mobile, DOB, Passwords, RoleId FROM User WHERE  Email=@Email AND Passwords=@Passwords";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", Email);
               
                cmd.Parameters.AddWithValue("@Passwords", Passwords);
                //cmd.Parameters.AddWithValue("@First_name", First_Name);
               
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows == false)
                    {
                        return null;

                    }
                    if (reader.Read())
                    {
                        user = new User
                        {
                            Id = reader.GetInt32("Id"),
                            First_Name = reader["First_name"].ToString(),
                            Last_Name = reader["Last_name"].ToString(),
                            Email = reader["Email"].ToString(),
                            Mobile = reader["Mobile"].ToString(),
                            DOB = reader.GetDateTime("DOB"),
                            Passwords = reader["Passwords"].ToString(),
                            RoleId = reader.GetInt32("RoleId")
                        };
                    }
                }
               
            }
            return user;

            //con.Open();
            //string query = "SELECT * FROM User WHERE Email=@Email AND Passwords=@Passwords";
            //MySqlCommand cmd = new MySqlCommand(query, con);
            //cmd.Parameters.AddWithValue("@Email", Email);
            //cmd.Parameters.AddWithValue("@Passwords", Passwords);
            //cmd.Parameters.AddWithValue("@First_name", First_name);



            //using (var reader = cmd.ExecuteReader())
            //{
            //    if (reader.Read())
            //    {
            //        user = new User
            //        {
            //            Id = reader.GetInt32("Id"),
            //            Last_Name = reader["Last_name"].ToString(),
            //            Email = reader["Email"].ToString(),
            //            Mobile = reader["Mobile"].ToString(),
            //            DOB = reader.GetDateTime("DOB"),
            //            Passwords = reader["Passwords"].ToString(),
            //            RoleId = reader.GetInt32("RoleId")
            //        };
            //    }
            //}
            //return user;
        }

        private User Json(string v)
        {
            throw new NotImplementedException();
        }

        public void DeleteUser(int id)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM User WHERE Id = @Id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.ExecuteNonQuery();
            }
        }
        public User GetById(int id)
        {
            User user = null;
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, First_name, Last_name, Email, Mobile, DOB, Passwords, RoleId FROM User WHERE Id=@Id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        user = new User
                        {
                            Id = reader.GetInt32("Id"),
                            First_Name = reader["First_name"].ToString(),
                            Last_Name = reader["Last_name"].ToString(),
                            Email = reader["Email"].ToString(),
                            Mobile = reader["Mobile"].ToString(),
                            DOB = reader.GetDateTime("DOB"),
                            Passwords = reader["Passwords"]?.ToString(),
                            RoleId = reader.GetInt32("RoleId")
                        };
                    }
                }

            }
            return user;
        }
        public void UpdateUser(User user)
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();

                string selectQuery = "SELECT * FROM User WHERE Id = @Id";
                MySqlCommand selectCmd = new MySqlCommand(selectQuery, conn);
                selectCmd.Parameters.AddWithValue("@Id", user.Id);

                MySqlDataReader reader = selectCmd.ExecuteReader();
                User existingUser = null;

                if (reader.Read())
                {
                    existingUser = new User
                    {
                        Id = reader.GetInt32("Id"),
                        First_Name = reader["First_Name"].ToString(),
                        Last_Name = reader["Last_Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        Mobile = reader["Mobile"].ToString(),
                        DOB = reader.GetDateTime("DOB"),
                        Passwords = reader["Passwords"].ToString(),
                        RoleId = Convert.ToInt32(reader["RoleId"])
                    };
                }
                reader.Close();

                if (existingUser == null) return; 

                existingUser.First_Name = string.IsNullOrEmpty(user.First_Name) ? existingUser.First_Name : user.First_Name;
                existingUser.Last_Name = string.IsNullOrEmpty(user.Last_Name) ? existingUser.Last_Name : user.Last_Name;
                existingUser.Email = string.IsNullOrEmpty(user.Email) ? existingUser.Email : user.Email;
                existingUser.Mobile = string.IsNullOrEmpty(user.Mobile) ? existingUser.Mobile : user.Mobile;
                existingUser.DOB = user.DOB == DateTime.MinValue ? existingUser.DOB : user.DOB;
                existingUser.Passwords = string.IsNullOrEmpty(user.Passwords) ? existingUser.Passwords : user.Passwords;
                existingUser.RoleId = user.RoleId == 0 ? existingUser.RoleId : user.RoleId;

                string updateQuery = @"UPDATE User 
                               SET First_Name=@First_Name, Last_Name=@Last_Name, Email=@Email, 
                                   Mobile=@Mobile, DOB=@DOB, Passwords=@Passwords, RoleId=@RoleId 
                               WHERE Id=@Id";

                MySqlCommand updateCmd = new MySqlCommand(updateQuery, conn);

                updateCmd.Parameters.AddWithValue("@First_Name", existingUser.First_Name);
                updateCmd.Parameters.AddWithValue("@Last_Name", existingUser.Last_Name);
                updateCmd.Parameters.AddWithValue("@Email", existingUser.Email);
                updateCmd.Parameters.AddWithValue("@Mobile", existingUser.Mobile);
                updateCmd.Parameters.AddWithValue("@DOB", existingUser.DOB);
                updateCmd.Parameters.AddWithValue("@Passwords", existingUser.Passwords);
                updateCmd.Parameters.AddWithValue("@RoleId", existingUser.RoleId);
                updateCmd.Parameters.AddWithValue("@Id", existingUser.Id);

                updateCmd.ExecuteNonQuery();
            }
        }
        public List<User> GetUserId()
        {
            var user = new List<User>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, First_Name FROM User where RoleId=98";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        user.Add(new User
                        {
                            Id = reader.GetInt32("Id"),
                            First_Name = reader.GetString("First_Name")
                        });
                    }
                }
            }
            return user;
        }
        public List<User> GetMemberId()
        {
            var user = new List<User>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, First_Name FROM User where RoleId=99";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        user.Add(new User
                        {
                            Id = reader.GetInt32("Id"),
                            First_Name = reader.GetString("First_Name")
                        });
                    }
                }
            }
            return user;
        }

    }
}

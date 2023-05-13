using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using ClassLibrary.BLL;
using ClassLibrary.Interfaces;

namespace ClassLibrary.DAL
{
    public class UserDAL : BaseDAL, IUserManagement
    {
        public bool Create(User user)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "INSERT INTO [User] (Username, Password, Salt, Email, RegistrationDate, Country, UsernameColour, ProfilePicture, Bio, Banned, IsAdmin) VALUES (@username, @password, @salt, @email, @registrationDate, @country, @usernameColour, @profilePicture, @bio, @banned, @isAdmin)";

                    string salt = BCrypt.Net.BCrypt.GenerateSalt();
                    string hashPassword = BCrypt.Net.BCrypt.HashPassword(user.Password, salt);
                    user.Password = hashPassword;

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", user.Username);
                        cmd.Parameters.AddWithValue("@password", user.Password);
                        cmd.Parameters.AddWithValue("@salt", salt);
                        cmd.Parameters.AddWithValue("@email", user.Email);
                        cmd.Parameters.AddWithValue("@registrationDate", user.RegistrationDate.ToDateTime(TimeOnly.MinValue));
                        cmd.Parameters.AddWithValue("@country", user.Country ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@usernameColour", user.UsernameColour);
                        cmd.Parameters.AddWithValue("@profilePicture", user.ProfilePicture);
                        cmd.Parameters.AddWithValue("@bio", user.Bio ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@banned", user.Banned ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@isAdmin", user.IsAdmin);

                        conn.Open();
                        int result = cmd.ExecuteNonQuery();

                        if (result < 0) return false;
                    }

                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public User[] ReadAll()
        {
            try
            {
                List<User> users = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM [User]";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            users.Add(new User(Convert.ToInt32(dr[0]), dr[1].ToString(), dr[2].ToString(), dr[4].ToString(), DateOnly.FromDateTime(Convert.ToDateTime(dr[5])), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), dr[9].ToString(), Convert.ToBoolean(dr[10]), Convert.ToBoolean(dr[11])));
                        }
                    }

                }
                return users.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool Update(User user)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "UPDATE [User] SET Username = @username, Password = @password, Email = @email, Country = @country, UsernameColour = @usernameColour, ProfilePicture = @profilePicture, Bio = @bio, Banned = @banned WHERE Id = @id";

                    string salt = GetSalt(user);
                    string hashPassword = BCrypt.Net.BCrypt.HashPassword(user.Password, salt);

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", user.Id);
                        cmd.Parameters.AddWithValue("@username", user.Username);
                        cmd.Parameters.AddWithValue("@password", user.Password);
                        cmd.Parameters.AddWithValue("@email", user.Email);
                        cmd.Parameters.AddWithValue("@country", user.Country ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@usernameColour", user.UsernameColour);
                        cmd.Parameters.AddWithValue("@profilePicture", user.ProfilePicture);
                        cmd.Parameters.AddWithValue("@bio", user.Bio ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@banned", user.Banned);

                        conn.Open();
                        int result = cmd.ExecuteNonQuery();

                        if (result < 0) return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool Delete(User user)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "DELETE FROM [User] WHERE Id = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", user.Id);

                        conn.Open();
                        int result = cmd.ExecuteNonQuery();

                        if (result < 0) return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public string GetSalt(User user)
        {
            try
            {
                string salt = string.Empty;
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT Salt FROM [User] Where Id = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", user.Id);

                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        if (dr.Read())
                        {
                            salt = dr[0].ToString();
                        }
                    }

                }
                return salt;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public User LoginUsername(string username, string password)
        {
            foreach (User user in ReadAll())
            {
                string salt = GetSalt(user);
                string hashPassword = BCrypt.Net.BCrypt.HashPassword(password, salt);

                if (user.Username == username && user.Password == hashPassword)
                    return user;
            }
            return null;
        }

        public User LoginEmail(string email, string password)
        {
            foreach (User user in ReadAll())
            { 
                string salt = GetSalt(user);
                string hashPassword = BCrypt.Net.BCrypt.HashPassword(password, salt);

                if (user.Email == email && user.Password == hashPassword)
                    return user;
            }
            return null;
        }

        public User GetUserFromUsername(string username)
        {
            foreach (User user in ReadAll())
            {
                if (user.Username == username)
                    return user;
            }
            return null;
        }
    }
}


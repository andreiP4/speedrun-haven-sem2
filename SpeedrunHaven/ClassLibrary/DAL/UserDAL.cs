using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using ClassLibrary.BLL;

    
namespace ClassLibrary.DAL
{
    public class UserDAL : BaseDAL
    {
        public bool Create(User user)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "INSERT INTO [User] (Username, Password, Email, Role, RegistrationDate, Country, UsernameColour, ProfilePicture, Bio, BannedState) VALUES (@username, @password, @email, @role, @registrationDate, @country, @usernameColour, @profilePicture, @bio, @bannedState)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", user.Username);
                        cmd.Parameters.AddWithValue("@password", user.Password);
                        cmd.Parameters.AddWithValue("@email", user.Email);
                        cmd.Parameters.AddWithValue("@role", user.Role);
                        cmd.Parameters.AddWithValue("@registrationDate", user.RegistrationDate.ToDateTime(TimeOnly.MinValue));
                        cmd.Parameters.AddWithValue("@country", user.Country ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@usernameColour", user.UsernameColour);
                        cmd.Parameters.AddWithValue("@profilePicture", user.ProfilePicture);
                        cmd.Parameters.AddWithValue("@bio", user.Bio ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@bannedState", user.Banned);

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
                            RoleType role;
                            Enum.TryParse(dr[3].ToString(), true, out role);
                            users.Add(new User(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), role, DateOnly.FromDateTime(Convert.ToDateTime(dr[4])), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), dr[8].ToString(), Convert.ToBoolean(dr[9])));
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
                    string sql = "UPDATE [User] SET Password = @password, Email = @email, Country = @country, UsernameColour = @usernameColour, ProfilePicture = @profilePicture, Bio = @bio, BannedState = @bannedState WHERE Username = @username";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", user.Username);
                        cmd.Parameters.AddWithValue("@password", user.Password);
                        cmd.Parameters.AddWithValue("@email", user.Email);
                        cmd.Parameters.AddWithValue("@country", user.Country ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@usernameColour", user.UsernameColour);
                        cmd.Parameters.AddWithValue("@profilePicture", user.ProfilePicture);
                        cmd.Parameters.AddWithValue("@bio", user.Bio ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@bannedState", user.Banned);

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
                    string sql = "DELETE FROM [User] WHERE Username = @username";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", user.Username);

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

        public User LoginUsername(string username, string password)
        {
            foreach (User user in ReadAll())
            {
                if (user.Username == username && user.Password == password)
                    return user;
            }
            return null;
        }

        public User LoginEmail(string email, string password)
        {
            foreach (User user in ReadAll())
            {
                if (user.Email == email && user.Password == password)
                    return user;
            }
            return null;
        }
    }
}


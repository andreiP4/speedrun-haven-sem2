using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary.BLL;
using ClassLibrary.Controllers;
using System.Data.SqlClient;
using ClassLibrary.Interfaces;

namespace ClassLibrary.DAL
{
	public class BanDAL : BaseDAL, IBanManagement
	{
		public bool Create(Ban ban)
		{
			try
			{
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "INSERT INTO Ban (StartDate, EndDate, Reason, BannedMemberID, AdminID) VALUES (@startDate, @endDate, @reason, @bannedMemberId, @adminId)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@startDate", ban.StartDate.ToDateTime(TimeOnly.MinValue));
                        cmd.Parameters.AddWithValue("@endDate", ban.EndDate.ToDateTime(TimeOnly.MinValue));
                        cmd.Parameters.AddWithValue("@reason", ban.Reason);
                        cmd.Parameters.AddWithValue("@bannedMemberId", ban.Member.Id);
                        cmd.Parameters.AddWithValue("@adminId", ban.Admin.Id);
                        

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

        public Ban[] ReadAll()
        {
            try
            {
                UserController userController = new UserController(new UserDAL());
                List<Ban> bans = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Ban";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            int memberId = Convert.ToInt32(dr[4]);
                            int adminId = Convert.ToInt32(dr[5]);

                            User member = userController.GetUserFromId(memberId);
                            User admin = userController.GetUserFromId(adminId);

                            bans.Add(new Ban(Convert.ToInt32(dr[0]), DateOnly.FromDateTime(Convert.ToDateTime(dr[1])), DateOnly.FromDateTime(Convert.ToDateTime(dr[2])), dr[3].ToString(), member, admin));
                        }
                    }

                }
                return bans.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

		public Ban[] ReadAllSearch(string search)
		{
			try
			{
				UserController userController = new UserController(new UserDAL());
				List<Ban> bans = new();
				using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
				{
					string sql = "SELECT * FROM Ban AS b INNER JOIN [User] AS u ON b.BannedMemberId = u.Id WHERE u.Username LIKE @search";

					using (SqlCommand cmd = new SqlCommand(sql, conn))
					{
                        cmd.Parameters.AddWithValue("@search", "%" + search + "%");
						conn.Open();
						SqlDataReader dr = cmd.ExecuteReader();

						while (dr.Read())
						{
							int memberId = Convert.ToInt32(dr[4]);
							int adminId = Convert.ToInt32(dr[5]);

							User member = userController.GetUserFromId(memberId);
							User admin = userController.GetUserFromId(adminId);

							bans.Add(new Ban(Convert.ToInt32(dr[0]), DateOnly.FromDateTime(Convert.ToDateTime(dr[1])), DateOnly.FromDateTime(Convert.ToDateTime(dr[2])), dr[3].ToString(), member, admin));
						}
					}

				}
				return bans.ToArray();
			}
			catch (Exception ex)
			{
				return null;
			}
		}

		public Ban[] ReadAll(int id)
        {
            try
            {
                UserController userController = new UserController(new UserDAL());
                List<Ban> bans = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Ban WHERE MemberID = @memberId";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@memberId", id);

                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            int memberId = Convert.ToInt32(dr[4]);
                            int adminId = Convert.ToInt32(dr[5]);

                            User member = userController.GetUserFromId(memberId);
                            User admin = userController.GetUserFromId(adminId);

                            bans.Add(new Ban(Convert.ToInt32(dr[0]), DateOnly.FromDateTime(Convert.ToDateTime(dr[1])), DateOnly.FromDateTime(Convert.ToDateTime(dr[2])), dr[3].ToString(), member, admin));
                        }
                    }

                }
                return bans.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool Update(Ban ban)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "UPDATE Ban SET EndDate = @endDate, Reason = @reason WHERE Id = @id";


                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", ban.Id);
                        cmd.Parameters.AddWithValue("@endDate", ban.EndDate.ToDateTime(TimeOnly.MinValue));
                        cmd.Parameters.AddWithValue("@reason", ban.Reason);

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

        public bool Delete(Ban ban)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "DELETE FROM Ban WHERE Id = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", ban.Id);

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

        public bool DeleteAll(int id)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "DELETE FROM Ban WHERE BannedMemberID = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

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
    }
}

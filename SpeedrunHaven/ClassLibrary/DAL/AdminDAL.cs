using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using ClassLibrary.BLL;

namespace ClassLibrary.DAL
{
	public class AdminDAL : BaseDAL
	{
		public bool Create(Admin admin)
		{
			try
			{
				using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
				{
					string sql = "INSERT INTO Admin (Username, Password, Email) VALUES (@username, @password, @email)";

					using (SqlCommand cmd = new SqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@username", admin.Username);
						cmd.Parameters.AddWithValue("@password", admin.Password);
						cmd.Parameters.AddWithValue("@email", admin.Email);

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

		public Admin? Read(string username)
		{
			try
			{
				Admin foundAdmin = null;
				using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
				{
					string sql = "SELECT * FROM Admin WHERE Username = @username";

					using (SqlCommand cmd = new SqlCommand(sql, conn))
					{
						conn.Open();
						cmd.Parameters.AddWithValue("@username", username);
						SqlDataReader dr = cmd.ExecuteReader();
						if (dr.Read())
						{
							Admin admin = new Admin(dr[0].ToString(), dr[1].ToString(), dr[2].ToString());
							foundAdmin = admin;
						}
					}
				}
				return foundAdmin;
			}
			catch (Exception ex)
			{
				return null;
			}
		}

		public bool Delete(Admin admin)
		{
			try
			{
				using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
				{
					string sql = "DELETE FROM Admin WHERE Username = @username";

					using (SqlCommand cmd = new SqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@username", admin.Username);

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

		public Admin[] ReadAll()
		{
			try
			{
				List<Admin> admins = new List<Admin>();
				using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
				{
					string sql = "SELECT * FROM Admin";

					using (SqlCommand cmd = new SqlCommand(sql, conn))
					{
						conn.Open();
						SqlDataReader dr = cmd.ExecuteReader();
						while (dr.Read())
						{
							Admin admin = new Admin(dr[0].ToString(), dr[1].ToString(), dr[2].ToString());
							admins.Add(admin);
						}
					}
				}
				return admins.ToArray();
			}
			catch (Exception ex)
			{
				return null;
			}
		}
	}
}

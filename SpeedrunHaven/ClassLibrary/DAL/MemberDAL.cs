using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary.BLL;
using System.Data.SqlClient;

namespace ClassLibrary.DAL
{
	public class MemberDAL : BaseDAL
	{
		public bool Create(Member member)
		{
			try
			{
				using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
				{
					string sql = "INSERT INTO Member (Username, Password, Email, RegistrationDate, Country, UsernameColour, ProfilePicture, Bio, BannedState) VALUES (@username, @password, @email, @registrationDate, @country, @usernameColour, @profilePicture, @bio, @bannedState)";

					using (SqlCommand cmd = new SqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@username", member.Username);
						cmd.Parameters.AddWithValue("@password", member.Password);
						cmd.Parameters.AddWithValue("@email", member.Email);
						cmd.Parameters.AddWithValue("@registrationDate", member.RegistrationDate.ToDateTime(TimeOnly.MinValue));
						cmd.Parameters.AddWithValue("@country", member.Country ?? (object)DBNull.Value);
						cmd.Parameters.AddWithValue("@usernameColour", member.UsernameColour);
						cmd.Parameters.AddWithValue("@profilePicture", member.ProfilePicture);
						cmd.Parameters.AddWithValue("@bio", member.Bio ?? (object)DBNull.Value);
						cmd.Parameters.AddWithValue("@bannedState", member.Banned);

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

		public IEnumerable<Member> Read()
		{
			try
			{
				List<Member> members = new();
				using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
				{
					string sql = "SELECT * FROM Member";

					using (SqlCommand cmd = new SqlCommand(sql, conn))
					{
						conn.Open();
						SqlDataReader dr = cmd.ExecuteReader();

						while(dr.Read())
						{
							members.Add(new Member(dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), dr[4].ToString(), dr[5].ToString(), dr[6].ToString(), dr[7].ToString(), Convert.ToBoolean(dr[8])));
						}

					}

				}
				return members.ToArray();
			}
			catch (Exception ex)
			{
				return null;
			}
		}

		public bool Update(Member member)
		{
			try
			{
				using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
				{
					string sql = "UPDATE Member SET Password = @password, Email = @email, Country = @country, UsernameColour = @usernameColour, ProfilePicture = @profilePicture, Bio = @bio, BannedState = @bannedState WHERE Username = @username";
					
					using (SqlCommand cmd = new SqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@username", member.Username);
						cmd.Parameters.AddWithValue("@password", member.Password);
						cmd.Parameters.AddWithValue("@email", member.Email);
						cmd.Parameters.AddWithValue("@country", member.Country ?? (object)DBNull.Value);
						cmd.Parameters.AddWithValue("@usernameColour", member.UsernameColour);
						cmd.Parameters.AddWithValue("@profilePicture", member.ProfilePicture);
						cmd.Parameters.AddWithValue("@bio", member.Bio ?? (object)DBNull.Value);
						cmd.Parameters.AddWithValue("@bannedState", member.Banned);

						conn.Open();
						int result = cmd.ExecuteNonQuery();

						if (result < 0) return false;
					} 
				}
				return true;
			}
			catch(Exception ex)
			{
				return false;
			}
		}

		public bool Delete(Member member)
		{
			try
			{
				using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
				{
					string sql = "DELETE FROM Member WHERE Username = @username";

					using (SqlCommand cmd = new SqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@username", member.Username);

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

		public Member LoginUsername(string username, string password) 
		{
			foreach (Member member in Read())
			{
				if (member.Username == username && member.Password == password)
					return member;
			}
			return null;
		}

		public Member LoginEmail(string email, string password)
		{
			foreach (Member member in Read())
			{
				if (member.Email == email && member.Password == password)
					return member;
			}
			return null;
		}
	}
}

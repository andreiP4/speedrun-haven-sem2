using ClassLibrary.BLL;
using ClassLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.DAL
{
	public class GameDAL : BaseDAL, IGameManagement
	{
		public bool Create(Game game)
		{
			try
			{
				using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
				{
					string sql = "INSERT INTO Game (Name, Company, ReleaseDate, TrailerLink, NumberOfRuns, NumberOfPlayers, BestTime, TotalTime, Genres, Platforms) VALUES (@name, @company, @releaseDate, @trailerLink, @numberOfRuns, @numberOfPlayers, @bestTime, @totalTime, @genres, @platforms)";

					using (SqlCommand cmd = new SqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@name", game.Name);
						cmd.Parameters.AddWithValue("@company", game.Company);
						cmd.Parameters.AddWithValue("@releaseDate", game.ReleaseDate);
						cmd.Parameters.AddWithValue("@trailerLink", game.TrailerLink);
						cmd.Parameters.AddWithValue("@numberOfRuns", game.NumberOfRuns);
						cmd.Parameters.AddWithValue("@numberOfPlayers", game.NumberOfPlayers);
						cmd.Parameters.AddWithValue("@bestTime", game.BestTime);
						cmd.Parameters.AddWithValue("@totalTime", game.TotalTime);
						cmd.Parameters.AddWithValue("@genres", game.Genres);
						cmd.Parameters.AddWithValue("@platforms", game.Platforms);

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

		public Game[] ReadAll()
		{
			try
			{
				List<Game> games = new();
				using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
				{
					string sql = "SELECT * FROM Game";

					using (SqlCommand cmd = new SqlCommand(sql, conn))
					{
						conn.Open();
						SqlDataReader dr = cmd.ExecuteReader();

						while (dr.Read())
						{
							Game game = new Game(Convert.ToInt32(dr[0]), dr[1].ToString(), dr[2].ToString(), Convert.ToDateTime(dr[3]), dr[4].ToString(), dr[5].ToString(), dr[6].ToString());
							games.Add(game);
						}

					}

				}
				return games.ToArray();
			}
			catch (Exception ex)
			{
				return null;
			}
		}

		public bool Delete(Game game)
		{
			try
			{
				using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
				{
					string sql = "DELETE FROM Game WHERE Id = @id";

					using (SqlCommand cmd = new SqlCommand(sql, conn))
					{
						cmd.Parameters.AddWithValue("@id", game.ID);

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

using ClassLibrary.BLL;
using ClassLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace UnitTest
{
    public class UnitTestGameDAL : UnitTestBaseDAL, IGameManagement
    {
        public bool Create(Game game)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "INSERT INTO Game (Name, Company, ReleaseDate, TrailerLink, NumberOfRuns, NumberOfPlayers, BestTimeHours, BestTimeMinutes, BestTimeSeconds, TotalTimeHours, TotalTimeMinutes, TotalTimeSeconds, Genres, Platforms, PictureLink) VALUES (@name, @company, @releaseDate, @trailerLink, @numberOfRuns, @numberOfPlayers, @bestTimeHours, @bestTimeMinutes, @bestTimeSeconds, @totalTimeHours, @totalTimeMinutes, @totalTimeSeconds, @genres, @platforms, @pictureLink)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", game.Name);
                        cmd.Parameters.AddWithValue("@company", game.Company);
                        cmd.Parameters.AddWithValue("@releaseDate", game.ReleaseDate);
                        cmd.Parameters.AddWithValue("@trailerLink", game.TrailerLink);
                        cmd.Parameters.AddWithValue("@numberOfRuns", game.NumberOfRuns);
                        cmd.Parameters.AddWithValue("@numberOfPlayers", game.NumberOfPlayers);
                        cmd.Parameters.AddWithValue("@bestTimeHours", game.BestTime.Hour);
                        cmd.Parameters.AddWithValue("@bestTimeMinutes", game.BestTime.Minute);
                        cmd.Parameters.AddWithValue("@bestTimeSeconds", game.BestTime.Second);
                        cmd.Parameters.AddWithValue("@totalTimeHours", game.TotalTime.Hour);
                        cmd.Parameters.AddWithValue("@totalTimeMinutes", game.TotalTime.Minute);
                        cmd.Parameters.AddWithValue("@totalTimeSeconds", game.TotalTime.Second);
                        cmd.Parameters.AddWithValue("@genres", game.Genres);
                        cmd.Parameters.AddWithValue("@platforms", game.Platforms);
                        cmd.Parameters.AddWithValue("@pictureLink", game.PictureLink);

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

        public Game? ReadById(int id)
        {
            try
            {
                Game game = null;
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Game WHERE Id = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        if (dr.Read())
                        {
                            int bestHours = Convert.ToInt32(dr[7]);
                            int bestMinutes = Convert.ToInt32(dr[8]);
                            int bestSeconds = Convert.ToInt32(dr[9]);
                            int totalHours = Convert.ToInt32(dr[10]);
                            int totalMinutes = Convert.ToInt32(dr[11]);
                            int totalSeconds = Convert.ToInt32(dr[12]);

                            TimeOnly bestTime = new TimeOnly(bestHours, bestMinutes, bestSeconds);
                            TimeOnly totalTime = new TimeOnly(totalHours, totalMinutes, totalSeconds);

                            game = new Game(Convert.ToInt32(dr[0]), dr[1].ToString(), dr[2].ToString(), DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), dr[4].ToString(), Convert.ToInt32(dr[5]), Convert.ToInt32(dr[6]), bestTime, totalTime, dr[13].ToString(), dr[14].ToString(), dr[15].ToString());
                        }

                    }

                }
                return game;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public Game[] ReadAll()
        {
            try
            {
                List<Game> games = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Game ORDER BY Name";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            int bestHours = Convert.ToInt32(dr[7]);
                            int bestMinutes = Convert.ToInt32(dr[8]);
                            int bestSeconds = Convert.ToInt32(dr[9]);
                            int totalHours = Convert.ToInt32(dr[10]);
                            int totalMinutes = Convert.ToInt32(dr[11]);
                            int totalSeconds = Convert.ToInt32(dr[12]);

                            TimeOnly bestTime = new TimeOnly(bestHours, bestMinutes, bestSeconds);
                            TimeOnly totalTime = new TimeOnly(totalHours, totalMinutes, totalSeconds);

                            Game game = new Game(Convert.ToInt32(dr[0]), dr[1].ToString(), dr[2].ToString(), DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), dr[4].ToString(), Convert.ToInt32(dr[5]), Convert.ToInt32(dr[6]), bestTime, totalTime, dr[13].ToString(), dr[14].ToString(), dr[15].ToString());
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

        public Game[] ReadOnePage(int page)
        {
            try
            {
                List<Game> games = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Game ORDER BY Name OFFSET @page ROWS FETCH FIRST 16 ROWS ONLY";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@page", page);
                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            int bestHours = Convert.ToInt32(dr[7]);
                            int bestMinutes = Convert.ToInt32(dr[8]);
                            int bestSeconds = Convert.ToInt32(dr[9]);
                            int totalHours = Convert.ToInt32(dr[10]);
                            int totalMinutes = Convert.ToInt32(dr[11]);
                            int totalSeconds = Convert.ToInt32(dr[12]);

                            TimeOnly bestTime = new TimeOnly(bestHours, bestMinutes, bestSeconds);
                            TimeOnly totalTime = new TimeOnly(totalHours, totalMinutes, totalSeconds);

                            Game game = new Game(Convert.ToInt32(dr[0]), dr[1].ToString(), dr[2].ToString(), DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), dr[4].ToString(), Convert.ToInt32(dr[5]), Convert.ToInt32(dr[6]), bestTime, totalTime, dr[13].ToString(), dr[14].ToString(), dr[15].ToString());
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

        public Game[] ReadOnePageByName(int page, string name)
        {
            try
            {
                List<Game> games = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Game WHERE Name LIKE @name ORDER BY Name OFFSET @page ROWS FETCH FIRST 4 ROWS ONLY";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", "%" + name + "%");
                        cmd.Parameters.AddWithValue("@page", page * 4);
                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            int bestHours = Convert.ToInt32(dr[7]);
                            int bestMinutes = Convert.ToInt32(dr[8]);
                            int bestSeconds = Convert.ToInt32(dr[9]);
                            int totalHours = Convert.ToInt32(dr[10]);
                            int totalMinutes = Convert.ToInt32(dr[11]);
                            int totalSeconds = Convert.ToInt32(dr[12]);

                            TimeOnly bestTime = new TimeOnly(bestHours, bestMinutes, bestSeconds);
                            TimeOnly totalTime = new TimeOnly(totalHours, totalMinutes, totalSeconds);

                            Game game = new Game(Convert.ToInt32(dr[0]), dr[1].ToString(), dr[2].ToString(), DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), dr[4].ToString(), Convert.ToInt32(dr[5]), Convert.ToInt32(dr[6]), bestTime, totalTime, dr[13].ToString(), dr[14].ToString(), dr[15].ToString());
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

        public Game[] ReadAllByName(string name)
        {
            try
            {
                List<Game> games = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Game WHERE Name LIKE @name ORDER BY Name";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", "%" + name + "%");

                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            int bestHours = Convert.ToInt32(dr[7]);
                            int bestMinutes = Convert.ToInt32(dr[8]);
                            int bestSeconds = Convert.ToInt32(dr[9]);
                            int totalHours = Convert.ToInt32(dr[10]);
                            int totalMinutes = Convert.ToInt32(dr[11]);
                            int totalSeconds = Convert.ToInt32(dr[12]);

                            TimeOnly bestTime = new TimeOnly(bestHours, bestMinutes, bestSeconds);
                            TimeOnly totalTime = new TimeOnly(totalHours, totalMinutes, totalSeconds);

                            Game game = new Game(Convert.ToInt32(dr[0]), dr[1].ToString(), dr[2].ToString(), DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), dr[4].ToString(), Convert.ToInt32(dr[5]), Convert.ToInt32(dr[6]), bestTime, totalTime, dr[13].ToString(), dr[14].ToString(), dr[15].ToString());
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

        public Game[] ReadAllByCompany(string company)
        {
            try
            {
                List<Game> games = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Game WHERE Company LIKE @company";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@company", "%" + company + "%");

                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            int bestHours = Convert.ToInt32(dr[7]);
                            int bestMinutes = Convert.ToInt32(dr[8]);
                            int bestSeconds = Convert.ToInt32(dr[9]);
                            int totalHours = Convert.ToInt32(dr[10]);
                            int totalMinutes = Convert.ToInt32(dr[11]);
                            int totalSeconds = Convert.ToInt32(dr[12]);

                            TimeOnly bestTime = new TimeOnly(bestHours, bestMinutes, bestSeconds);
                            TimeOnly totalTime = new TimeOnly(totalHours, totalMinutes, totalSeconds);

                            Game game = new Game(Convert.ToInt32(dr[0]), dr[1].ToString(), dr[2].ToString(), DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), dr[4].ToString(), Convert.ToInt32(dr[5]), Convert.ToInt32(dr[6]), bestTime, totalTime, dr[13].ToString(), dr[14].ToString(), dr[15].ToString());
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

        public bool Update(Game game)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "UPDATE Game SET Name = @name, Company = @company, ReleaseDate = @releaseDate, TrailerLink = @trailerLink, NumberOfRuns = @numberOfRuns, NumberOfPlayers = @numberOfPlayers, BestTimeHours = @bestTimeHours, BestTimeMinutes = @bestTimeMinutes, BestTimeSeconds = @bestTimeSeconds, TotalTimeHours = @totalTimeHours, TotalTimeMinutes = @totalTimeMinutes, TotalTimeSeconds = @totalTimeSeconds, Genres = @genres, Platforms = @platforms, PictureLink = @pictureLink WHERE Id = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", game.ID);
                        cmd.Parameters.AddWithValue("@name", game.Name);
                        cmd.Parameters.AddWithValue("@company", game.Company);
                        cmd.Parameters.AddWithValue("@releaseDate", game.ReleaseDate);
                        cmd.Parameters.AddWithValue("@trailerLink", game.TrailerLink);
                        cmd.Parameters.AddWithValue("@numberOfRuns", game.NumberOfRuns);
                        cmd.Parameters.AddWithValue("@numberOfPlayers", game.NumberOfPlayers);
                        cmd.Parameters.AddWithValue("@bestTimeHours", game.BestTime.Hour);
                        cmd.Parameters.AddWithValue("@bestTimeMinutes", game.BestTime.Minute);
                        cmd.Parameters.AddWithValue("@bestTimeSeconds", game.BestTime.Second);
                        cmd.Parameters.AddWithValue("@totalTimeHours", game.TotalTime.Hour);
                        cmd.Parameters.AddWithValue("@totalTimeMinutes", game.TotalTime.Minute);
                        cmd.Parameters.AddWithValue("@totalTimeSeconds", game.TotalTime.Second);
                        cmd.Parameters.AddWithValue("@genres", game.Genres);
                        cmd.Parameters.AddWithValue("@platforms", game.Platforms);
                        cmd.Parameters.AddWithValue("@pictureLink", game.PictureLink);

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

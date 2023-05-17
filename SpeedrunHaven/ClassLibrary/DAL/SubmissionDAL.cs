using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using ClassLibrary.BLL;
using ClassLibrary.Interfaces;
using ClassLibrary.Controllers;

namespace ClassLibrary.DAL
{
	public class SubmissionDAL : BaseDAL, ISubmissionManagement
	{
        #region Create
        public bool Create(RankedSubmission submission)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "INSERT INTO Submission (MemberID, GameID, Date, Hours, Minutes, Seconds, Platform, ApprovalState, PendingState, Link, Rank, TAS, Glitchless, AnyPercent) VALUES (@memberID, @gameID, @date, @hours, @minutes, @seconds, @platform, @approvalState, @pendingState, @link, @rank, @tas, @glitchless, @anypercent)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@memberID", submission.User.Id);
                        cmd.Parameters.AddWithValue("@gameID", submission.Game.ID);
                        cmd.Parameters.AddWithValue("@date", submission.Date.ToDateTime(TimeOnly.MinValue));
                        cmd.Parameters.AddWithValue("@hours", submission.TotalTime.Hour);
                        cmd.Parameters.AddWithValue("@minutes", submission.TotalTime.Minute);
                        cmd.Parameters.AddWithValue("@seconds", submission.TotalTime.Second);
                        cmd.Parameters.AddWithValue("@platform", submission.Platform.ToString());
                        cmd.Parameters.AddWithValue("@approvalState", submission.Approved);
                        cmd.Parameters.AddWithValue("@pendingState", submission.Pending);
                        cmd.Parameters.AddWithValue("@link", submission.Link);
                        cmd.Parameters.AddWithValue("@rank", submission.Rank);
                        cmd.Parameters.AddWithValue("@tas", DBNull.Value);
                        cmd.Parameters.AddWithValue("@glitchless", DBNull.Value);
                        cmd.Parameters.AddWithValue("@anypercent", DBNull.Value);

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

        public bool Create(UnrankedSubmission submission)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "INSERT INTO Submission (MemberID, GameID, Date, Hours, Minutes, Seconds, Platform, ApprovalState, PendingState, Link, Rank, TAS, Glitchless, AnyPercent) VALUES (@memberID, @gameID, @date, @hours, @minutes, @seconds, @platform, @approvalState, @pendingState, @link, @rank, @tas, @glitchless, @anypercent)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@memberID", submission.User.Id);
                        cmd.Parameters.AddWithValue("@gameID", submission.Game.ID);
                        cmd.Parameters.AddWithValue("@date", submission.Date.ToDateTime(TimeOnly.MinValue));
                        cmd.Parameters.AddWithValue("@hours", submission.TotalTime.Hour);
                        cmd.Parameters.AddWithValue("@minutes", submission.TotalTime.Minute);
                        cmd.Parameters.AddWithValue("@seconds", submission.TotalTime.Second);
                        cmd.Parameters.AddWithValue("@platform", submission.Platform.ToString());
                        cmd.Parameters.AddWithValue("@approvalState", DBNull.Value);
                        cmd.Parameters.AddWithValue("@pendingState", DBNull.Value);
                        cmd.Parameters.AddWithValue("@link", DBNull.Value);
                        cmd.Parameters.AddWithValue("@rank", DBNull.Value);
                        cmd.Parameters.AddWithValue("@tas", submission.TAS);
                        cmd.Parameters.AddWithValue("@glitchless", submission.Glitchless);
                        cmd.Parameters.AddWithValue("@anypercent", submission.AnyPercent);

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

        #endregion

        #region Read

        public Submission[] ReadAllMember(int id)
        {
            try
            {
                UserController userController = new UserController(new UserDAL());
                GameController gameController = new GameController(new GameDAL());
                List<Submission> submissions = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Submission WHERE MemberID = @memberId";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@memberId", id);

                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            User user = userController.GetUserFromId(Convert.ToInt32(dr[1]));
                            Game game = gameController.ReadByID(Convert.ToInt32(dr[2]));

                            int hours = Convert.ToInt32(dr[4]);
                            int minutes = Convert.ToInt32(dr[5]);
                            int seconds = Convert.ToInt32(dr[6]);

                            TimeOnly time = new TimeOnly(hours, minutes, seconds);
                            EnumPlatform platform;

                            Enum.TryParse<EnumPlatform>(dr[7].ToString(), true, out platform);


                            submissions.Add(new Submission(Convert.ToInt32(dr[0]), user, game, DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), time, platform));
                        }
                    }

                }
                return submissions.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #endregion

        #region ReadRanked

        public RankedSubmission ReadRanked(int id)
        {
            try
            {
                UserController userController = new UserController(new UserDAL());
                GameController gameController = new GameController(new GameDAL());
                RankedSubmission submission = null;
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Submission WHERE Id = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        if (dr.Read())
                        {
                            User user = userController.GetUserFromId(Convert.ToInt32(dr[1]));
                            Game game = gameController.ReadByID(Convert.ToInt32(dr[2]));

                            int hours = Convert.ToInt32(dr[4]);
                            int minutes = Convert.ToInt32(dr[5]);
                            int seconds = Convert.ToInt32(dr[6]);

                            TimeOnly time = new TimeOnly(hours, minutes, seconds);
                            EnumPlatform platform;

                            Enum.TryParse<EnumPlatform>(dr[7].ToString(), true, out platform);


                            submission = new RankedSubmission(Convert.ToInt32(dr[0]), user, game, DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), time, platform, Convert.ToBoolean(dr[8]), Convert.ToBoolean(dr[9]), dr[10].ToString(), Convert.ToInt32(dr[11]));
                        }
                    }

                }
                return submission;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public RankedSubmission[] ReadAllRanked()
        {
            try
            {
                UserController userController = new UserController(new UserDAL());
                GameController gameController = new GameController(new GameDAL());
                List<RankedSubmission> submissions = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Submission WHERE Link IS NOT NULL";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            User user = userController.GetUserFromId(Convert.ToInt32(dr[1]));
                            Game game = gameController.ReadByID(Convert.ToInt32(dr[2]));

                            int hours = Convert.ToInt32(dr[4]);
                            int minutes = Convert.ToInt32(dr[5]);
                            int seconds = Convert.ToInt32(dr[6]);

                            TimeOnly time = new TimeOnly(hours, minutes, seconds);
                            EnumPlatform platform;

                            Enum.TryParse<EnumPlatform>(dr[7].ToString(), true, out platform);


                            submissions.Add(new RankedSubmission(Convert.ToInt32(dr[0]), user, game, DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), time, platform, Convert.ToBoolean(dr[8]), Convert.ToBoolean(dr[9]), dr[10].ToString(), Convert.ToInt32(dr[11])));
                        }
                    }

                }
                return submissions.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public RankedSubmission[] ReadAllPendingRanked()
        {
            try
            {
                UserController userController = new UserController(new UserDAL());
                GameController gameController = new GameController(new GameDAL());
                List<RankedSubmission> submissions = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Submission WHERE PendingState = @pendingState";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@pendingState", true);

                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            User user = userController.GetUserFromId(Convert.ToInt32(dr[1]));
                            Game game = gameController.ReadByID(Convert.ToInt32(dr[2]));

                            int hours = Convert.ToInt32(dr[4]);
                            int minutes = Convert.ToInt32(dr[5]);
                            int seconds = Convert.ToInt32(dr[6]);

                            TimeOnly time = new TimeOnly(hours, minutes, seconds);
                            EnumPlatform platform;

                            Enum.TryParse<EnumPlatform>(dr[7].ToString(), true, out platform);


                            submissions.Add(new RankedSubmission(Convert.ToInt32(dr[0]), user, game, DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), time, platform, Convert.ToBoolean(dr[8]), Convert.ToBoolean(dr[9]), dr[10].ToString(), Convert.ToInt32(dr[11])));
                        }
                    }

                }
                return submissions.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public RankedSubmission[] ReadAllRejectedRanked()
        {
            try
            {
                UserController userController = new UserController(new UserDAL());
                GameController gameController = new GameController(new GameDAL());
                List<RankedSubmission> submissions = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Submission WHERE PendingState = @pendingState AND ApprovedState = @approvedState";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@pendingState", false);
                        cmd.Parameters.AddWithValue("@approvedState", false);

                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            User user = userController.GetUserFromId(Convert.ToInt32(dr[1]));
                            Game game = gameController.ReadByID(Convert.ToInt32(dr[2]));

                            int hours = Convert.ToInt32(dr[4]);
                            int minutes = Convert.ToInt32(dr[5]);
                            int seconds = Convert.ToInt32(dr[6]);

                            TimeOnly time = new TimeOnly(hours, minutes, seconds);
                            EnumPlatform platform;

                            Enum.TryParse<EnumPlatform>(dr[7].ToString(), true, out platform);


                            submissions.Add(new RankedSubmission(Convert.ToInt32(dr[0]), user, game, DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), time, platform, Convert.ToBoolean(dr[8]), Convert.ToBoolean(dr[9]), dr[10].ToString(), Convert.ToInt32(dr[11])));
                        }
                    }

                }
                return submissions.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public RankedSubmission[] ReadAllApprovedRanked()
        {
            try
            {
                UserController userController = new UserController(new UserDAL());
                GameController gameController = new GameController(new GameDAL());
                List<RankedSubmission> submissions = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Submission WHERE ApprovedState = @approvedState";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@approvedState", true);

                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            User user = userController.GetUserFromId(Convert.ToInt32(dr[1]));
                            Game game = gameController.ReadByID(Convert.ToInt32(dr[2]));

                            int hours = Convert.ToInt32(dr[4]);
                            int minutes = Convert.ToInt32(dr[5]);
                            int seconds = Convert.ToInt32(dr[6]);

                            TimeOnly time = new TimeOnly(hours, minutes, seconds);
                            EnumPlatform platform;

                            Enum.TryParse<EnumPlatform>(dr[7].ToString(), true, out platform);


                            submissions.Add(new RankedSubmission(Convert.ToInt32(dr[0]), user, game, DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), time, platform, Convert.ToBoolean(dr[8]), Convert.ToBoolean(dr[9]), dr[10].ToString(), Convert.ToInt32(dr[11])));
                        }
                    }

                }
                return submissions.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public RankedSubmission[] ReadAllPendingMemberRanked(int id)
        {
            try
            {
                UserController userController = new UserController(new UserDAL());
                GameController gameController = new GameController(new GameDAL());
                List<RankedSubmission> submissions = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Submission WHERE MemberID = @memberId AND PendingState = @pendingState";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@memberId", id);
                        cmd.Parameters.AddWithValue("@pendingState", true);

                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            User user = userController.GetUserFromId(Convert.ToInt32(dr[1]));
                            Game game = gameController.ReadByID(Convert.ToInt32(dr[2]));

                            int hours = Convert.ToInt32(dr[4]);
                            int minutes = Convert.ToInt32(dr[5]);
                            int seconds = Convert.ToInt32(dr[6]);

                            TimeOnly time = new TimeOnly(hours, minutes, seconds);
                            EnumPlatform platform;

                            Enum.TryParse<EnumPlatform>(dr[7].ToString(), true, out platform);


                            submissions.Add(new RankedSubmission(Convert.ToInt32(dr[0]), user, game, DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), time, platform, Convert.ToBoolean(dr[8]), Convert.ToBoolean(dr[9]), dr[10].ToString(), Convert.ToInt32(dr[11])));
                        }
                    }

                }
                return submissions.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public RankedSubmission[] ReadAllApprovedMemberRanked(int id)
        {
            try
            {
                UserController userController = new UserController(new UserDAL());
                GameController gameController = new GameController(new GameDAL());
                List<RankedSubmission> submissions = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Submission WHERE MemberID = @memberId AND ApprovedState = @approvedState";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@memberId", id);
                        cmd.Parameters.AddWithValue("@approvedState", true);

                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            User user = userController.GetUserFromId(Convert.ToInt32(dr[1]));
                            Game game = gameController.ReadByID(Convert.ToInt32(dr[2]));

                            int hours = Convert.ToInt32(dr[4]);
                            int minutes = Convert.ToInt32(dr[5]);
                            int seconds = Convert.ToInt32(dr[6]);

                            TimeOnly time = new TimeOnly(hours, minutes, seconds);
                            EnumPlatform platform;

                            Enum.TryParse<EnumPlatform>(dr[7].ToString(), true, out platform);


                            submissions.Add(new RankedSubmission(Convert.ToInt32(dr[0]), user, game, DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), time, platform, Convert.ToBoolean(dr[8]), Convert.ToBoolean(dr[9]), dr[10].ToString(), Convert.ToInt32(dr[11])));
                        }
                    }

                }
                return submissions.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public RankedSubmission[] ReadAllRejectedMemberRanked(int id)
        {
            try
            {
                UserController userController = new UserController(new UserDAL());
                GameController gameController = new GameController(new GameDAL());
                List<RankedSubmission> submissions = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Submission WHERE MemberID = @memberId AND ApprovedState = @approvedState AND PendingState = @pendingState";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@memberId", id);
                        cmd.Parameters.AddWithValue("@approvedState", false);
                        cmd.Parameters.AddWithValue("@pendingState", false);

                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            User user = userController.GetUserFromId(Convert.ToInt32(dr[1]));
                            Game game = gameController.ReadByID(Convert.ToInt32(dr[2]));

                            int hours = Convert.ToInt32(dr[4]);
                            int minutes = Convert.ToInt32(dr[5]);
                            int seconds = Convert.ToInt32(dr[6]);

                            TimeOnly time = new TimeOnly(hours, minutes, seconds);
                            EnumPlatform platform;

                            Enum.TryParse<EnumPlatform>(dr[7].ToString(), true, out platform);


                            submissions.Add(new RankedSubmission(Convert.ToInt32(dr[0]), user, game, DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), time, platform, Convert.ToBoolean(dr[8]), Convert.ToBoolean(dr[9]), dr[10].ToString(), Convert.ToInt32(dr[11])));
                        }
                    }

                }
                return submissions.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public RankedSubmission[] ReadAllApprovedGameRanked(int id)
        {
            try
            {
                UserController userController = new UserController(new UserDAL());
                GameController gameController = new GameController(new GameDAL());
                List<RankedSubmission> submissions = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Submission WHERE GameID = @gameId AND ApprovedState = @approvedState";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@gameId", id);
                        cmd.Parameters.AddWithValue("@approvedState", true);

                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            User user = userController.GetUserFromId(Convert.ToInt32(dr[1]));
                            Game game = gameController.ReadByID(Convert.ToInt32(dr[2]));

                            int hours = Convert.ToInt32(dr[4]);
                            int minutes = Convert.ToInt32(dr[5]);
                            int seconds = Convert.ToInt32(dr[6]);

                            TimeOnly time = new TimeOnly(hours, minutes, seconds);
                            EnumPlatform platform;

                            Enum.TryParse<EnumPlatform>(dr[7].ToString(), true, out platform);


                            submissions.Add(new RankedSubmission(Convert.ToInt32(dr[0]), user, game, DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), time, platform, Convert.ToBoolean(dr[8]), Convert.ToBoolean(dr[9]), dr[10].ToString(), Convert.ToInt32(dr[11])));
                        }
                    }

                }
                return submissions.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public RankedSubmission[] ReadAllApprovedGameRankedSorted(int id)
        {
            try
            {
                UserController userController = new UserController(new UserDAL());
                GameController gameController = new GameController(new GameDAL());
                List<RankedSubmission> submissions = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Submission WHERE GameID = @gameId AND ApprovedState = @approvedState ORDER BY Rank";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@gameId", id);
                        cmd.Parameters.AddWithValue("@approvedState", true);

                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            User user = userController.GetUserFromId(Convert.ToInt32(dr[1]));
                            Game game = gameController.ReadByID(Convert.ToInt32(dr[2]));

                            int hours = Convert.ToInt32(dr[4]);
                            int minutes = Convert.ToInt32(dr[5]);
                            int seconds = Convert.ToInt32(dr[6]);

                            TimeOnly time = new TimeOnly(hours, minutes, seconds);
                            EnumPlatform platform;

                            Enum.TryParse<EnumPlatform>(dr[7].ToString(), true, out platform);


                            submissions.Add(new RankedSubmission(Convert.ToInt32(dr[0]), user, game, DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), time, platform, Convert.ToBoolean(dr[8]), Convert.ToBoolean(dr[9]), dr[10].ToString(), Convert.ToInt32(dr[11])));
                        }
                    }

                }
                return submissions.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #endregion

        #region ReadUnranked

        public UnrankedSubmission[] ReadAllUnranked()
        {
            try
            {
                UserController userController = new UserController(new UserDAL());
                GameController gameController = new GameController(new GameDAL());
                List<UnrankedSubmission> submissions = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Submission WHERE TAS IS NOT NULL";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {

                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            User user = userController.GetUserFromId(Convert.ToInt32(dr[1]));
                            Game game = gameController.ReadByID(Convert.ToInt32(dr[2]));

                            int hours = Convert.ToInt32(dr[4]);
                            int minutes = Convert.ToInt32(dr[5]);
                            int seconds = Convert.ToInt32(dr[6]);

                            TimeOnly time = new TimeOnly(hours, minutes, seconds);
                            EnumPlatform platform;

                            Enum.TryParse<EnumPlatform>(dr[7].ToString(), true, out platform);


                            submissions.Add(new UnrankedSubmission(Convert.ToInt32(dr[0]), user, game, DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), time, platform, Convert.ToBoolean(dr[12]), Convert.ToBoolean(dr[13]), Convert.ToBoolean(dr[14])));
                        }
                    }

                }
                return submissions.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public UnrankedSubmission[] ReadAllMemberUnranked(int id)
        {
            try
            {
                UserController userController = new UserController(new UserDAL());
                GameController gameController = new GameController(new GameDAL());
                List<UnrankedSubmission> submissions = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Submission WHERE TAS IS NOT NULL AND MemberID = @memberId";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@memberId", id);

                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            User user = userController.GetUserFromId(Convert.ToInt32(dr[1]));
                            Game game = gameController.ReadByID(Convert.ToInt32(dr[2]));

                            int hours = Convert.ToInt32(dr[4]);
                            int minutes = Convert.ToInt32(dr[5]);
                            int seconds = Convert.ToInt32(dr[6]);

                            TimeOnly time = new TimeOnly(hours, minutes, seconds);
                            EnumPlatform platform;

                            Enum.TryParse<EnumPlatform>(dr[7].ToString(), true, out platform);


                            submissions.Add(new UnrankedSubmission(Convert.ToInt32(dr[0]), user, game, DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), time, platform, Convert.ToBoolean(dr[12]), Convert.ToBoolean(dr[13]), Convert.ToBoolean(dr[14])));
                        }
                    }

                }
                return submissions.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public UnrankedSubmission[] ReadAllGameUnranked(int id)
        {
            try
            {
                UserController userController = new UserController(new UserDAL());
                GameController gameController = new GameController(new GameDAL());
                List<UnrankedSubmission> submissions = new();
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "SELECT * FROM Submission WHERE TAS IS NOT NULL AND GameID = @gameId";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@gameId", id);

                        conn.Open();
                        SqlDataReader dr = cmd.ExecuteReader();

                        while (dr.Read())
                        {
                            User user = userController.GetUserFromId(Convert.ToInt32(dr[1]));
                            Game game = gameController.ReadByID(Convert.ToInt32(dr[2]));

                            int hours = Convert.ToInt32(dr[4]);
                            int minutes = Convert.ToInt32(dr[5]);
                            int seconds = Convert.ToInt32(dr[6]);

                            TimeOnly time = new TimeOnly(hours, minutes, seconds);
                            EnumPlatform platform;

                            Enum.TryParse<EnumPlatform>(dr[7].ToString(), true, out platform);


                            submissions.Add(new UnrankedSubmission(Convert.ToInt32(dr[0]), user, game, DateOnly.FromDateTime(Convert.ToDateTime(dr[3])), time, platform, Convert.ToBoolean(dr[12]), Convert.ToBoolean(dr[13]), Convert.ToBoolean(dr[14])));
                        }
                    }

                }
                return submissions.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        #endregion

        #region Update

        public bool UpdateRanked(RankedSubmission submission)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "UPDATE Submission SET ApprovedState = @approvedState, PendingState = @pendingState, Link = @link, Rank = @rank WHERE Id = @id";


                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", submission.Id);
                        cmd.Parameters.AddWithValue("@approvedState", submission.Approved);
                        cmd.Parameters.AddWithValue("@pendingState", submission.Pending);
                        cmd.Parameters.AddWithValue("@link", submission.Link);
                        cmd.Parameters.AddWithValue("@rank", submission.Rank);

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

        #endregion

        #region Delete

        public bool Delete(Submission submission)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "DELETE FROM Submission WHERE Id = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", submission.Id);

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

        public bool DeleteAll(User user)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "DELETE FROM Submission WHERE MemberID = @id";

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

        public bool DeleteAll(Game game)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(CONNECTION_STRING);
                {
                    string sql = "DELETE FROM Submission WHERE GameID = @id";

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

        #endregion
    }
}

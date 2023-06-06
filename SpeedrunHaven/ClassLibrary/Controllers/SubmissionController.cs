using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary.BLL;
using ClassLibrary.DAL;
using ClassLibrary.Interfaces;

namespace ClassLibrary.Controllers
{
    public class SubmissionController
    {
        private ISubmissionManagement submissionManager;

        public SubmissionController(ISubmissionManagement _submissionManager)
        {
            submissionManager = _submissionManager;
        }

        public bool Create(RankedSubmission submission)
        {
            if (submission != null)
            {
                Strategy strategy = new FilterRanked();
                string query = strategy.Filter();
                foreach (RankedSubmission submission1 in ReadAllRanked(query))
                {
                    if (submission.Link == submission1.Link)
                        return false;
                }
                return submissionManager.Create(submission);
            }
            return false;
        }

        public bool Create(UnrankedSubmission submission)
        {
            if (submission != null)
                return submissionManager.Create(submission);
            return false;
        }

        public Submission[] ReadAllMember(int id)
        {
            return submissionManager.ReadAllMember(id);
        }

        public RankedSubmission ReadRanked(int id)
        {
            return submissionManager.ReadRanked(id);
        }

        public RankedSubmission[] ReadAllRanked(string query)
        {
            return submissionManager.ReadAllRanked(query);
        }

        public RankedSubmission[] ReadAllMemberRanked(int id, string query)
        {
            return submissionManager.ReadAllMemberRanked(id, query);
        }

        public RankedSubmission[] ReadAllApprovedGameRanked(int id, string query)
        {
            return submissionManager.ReadAllApprovedGameRanked(id, query);
        }
		public RankedSubmission[] ReadAllPendingSearch(string username, string platform, string game)
        {
            return submissionManager.ReadAllPendingSearch(username, platform, game);
        }
		public RankedSubmission[] ReadAllApprovedSearch(string username, string platform, string game)
        {
            return submissionManager.ReadAllApprovedSearch(username, platform, game);
        }

		public UnrankedSubmission[] ReadAllUnranked()
        {
            return submissionManager.ReadAllUnranked();
        }

        public UnrankedSubmission[] ReadAllMemberUnranked(int id)
        {
            return submissionManager.ReadAllMemberUnranked(id);
        }

        public UnrankedSubmission[] ReadAllGameUnranked(int id)
        {
            return submissionManager.ReadAllGameUnranked(id);
        }

        public bool UpdateRanked(RankedSubmission submission)
        {
            if (submission != null)
                return submissionManager.UpdateRanked(submission);
            return false;
        }

        public bool Delete(Submission submission)
        {
            if (submission != null)
                return submissionManager.Delete(submission);
            return false;
        }

        public bool DeleteAll(User user)
        {
            if (user != null)
                return submissionManager.DeleteAll(user);
            return false;
        }

        public bool DeleteAll(Game game)
        {
            if (game != null)
                return submissionManager.DeleteAll(game);
            return false;
        }

        public int CalculateRank(RankedSubmission submission)
        {
            if (submission != null)
            {
                int rank = PredictRank(submission)[0];
                int pos = PredictRank(submission)[1];
                Strategy strategy = new FilterApprovedGameSorted(); 
                string query = strategy.Filter();
                int gameId = submission.Game.ID;

                RankedSubmission[] submissions = ReadAllApprovedGameRanked(gameId, query);
                
                for (int i = pos; i < submissions.Count(); i++)
                {
                    submissions[i].Rank++;
                    submissionManager.UpdateRanked(submissions[i]);
                }
                return rank;
            }
            return 0;
		}

        public int[] PredictRank(RankedSubmission submission)
        {
            int[] results = new int[2];
            results[0] = 0;
            results[1] = 0;

            if (submission != null)
            {
                Strategy strategy = new FilterApprovedGameSorted();
                string query = strategy.Filter();
                int gameId = submission.Game.ID;
                TimeOnly time = submission.TotalTime;
                RankedSubmission[] submissions = ReadAllApprovedGameRanked(gameId, query);
                results[0] = submissions.Count() + 1;
                results[1] = submissions.Count() - 1;

				for (int pos = 0; pos < submissions.Count(); pos++)
                {
                    if (submissions[pos].TotalTime >= time)
                    {
                        results[0] = submissions[pos].Rank;
						results[1] = pos;
                        return results;
                    }
                }
            }
            return results;
        }


    }
}

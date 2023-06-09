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
        public SubmissionController()
        {

        }
        public SubmissionController(ISubmissionManagement _submissionManager)
        {
            submissionManager = _submissionManager;
        }

        public bool Create(RankedSubmission submission)
        {
            if (submission != null)
                return submissionManager.Create(submission);
            return false;
        }

        public bool Create(UnrankedSubmission submission)
        {
            if (submission != null)
                return submissionManager.Create(submission);
            return false;
        }

		public Submission[] ReadRecent(string username)
        {
            return submissionManager.ReadRecent(username);
        }

        public Submission[] ReadRecent(int memberId)
        {
            return submissionManager.ReadRecent(memberId);
        }

        public UnrankedSubmission[] ReadByGame(int gameId, string username)
        {
            return submissionManager.ReadByGame(gameId, username);
        }
        public UnrankedSubmission[] ReadByMember(int memberId)
        {
            return submissionManager.ReadByMember(memberId);
        }
		public RankedSubmission ReadRanked(int id)
        {
            return submissionManager.ReadRanked(id);
        }
        public RankedSubmission[] ReadRankedByMember(int memberId)
        {
            return submissionManager.ReadRankedByMember(memberId);
        }
		public RankedSubmission[] ReadPendingAdmin(int pendingSearch, string usernameSearch, string gameSearch, string platformSearch)
        {
            return submissionManager.ReadPendingAdmin(pendingSearch, usernameSearch, gameSearch, platformSearch);
        }
		public RankedSubmission[] ReadApprovedAdmin(int approvedSearch, string usernameSearch, string gameSearch, string platformSearch)
        {
            return submissionManager.ReadApprovedAdmin(approvedSearch, usernameSearch, gameSearch, platformSearch);
        }
		public RankedSubmission[] ReadRankedByGame(int gameId, string username)
        {
            return submissionManager.ReadRankedByGame(gameId, username);
        }

		public bool UpdateRanked(RankedSubmission submission)
        {
            if (submission != null)
                return submissionManager.UpdateRanked(submission);
            return false;
        }

        public bool Delete(RankedSubmission submission)
        {
            if (submission != null)
            {
                int game = submission.Game.ID;
                int rank = submission.Rank;
                foreach(RankedSubmission s in ReadRankedByGame(game, ""))
                {
                    if (s.Rank < rank)
                    {
                        s.Rank++;
                        submissionManager.UpdateRanked(s);
                    }
                }
                return submissionManager.Delete(submission);
                 
            }
            return false;
        }

        public int CalculateRank(RankedSubmission submission)
        {
            if (submission != null)
            {
                int rank = PredictRank(submission)[0];
                int pos = PredictRank(submission)[1];
                int gameId = submission.Game.ID;

                RankedSubmission[] submissions = ReadRankedByGame(gameId, "");
                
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
                int gameId = submission.Game.ID;
                TimeSpan time = submission.TotalTime;
                RankedSubmission[] submissions = ReadRankedByGame(gameId, "");
				results[0] = submissions.Count() + 1;
				results[1] = submissions.Count() + 1;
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

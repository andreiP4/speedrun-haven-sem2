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
                foreach (RankedSubmission submission1 in ReadAllPendingRanked())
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

        public RankedSubmission[] ReadAllRanked()
        {
            return submissionManager.ReadAllRanked();
        }

        public RankedSubmission[] ReadAllPendingRanked()
        {
            return submissionManager.ReadAllPendingRanked();
        }

        public RankedSubmission[] ReadAllApprovedRanked()
        {
            return submissionManager.ReadAllApprovedRanked();
        }

        public RankedSubmission[] ReadAllRejectedRanked()
        {
            return submissionManager.ReadAllRejectedRanked();
        }

        public RankedSubmission[] ReadAllPendingMemberRanked(int id)
        {
            return submissionManager.ReadAllPendingMemberRanked(id);
        }

        public RankedSubmission[] ReadAllApprovedMemberRanked(int id)
        {
            return submissionManager.ReadAllApprovedMemberRanked(id);
        }

        public RankedSubmission[] ReadAllRejectedMemberRanked(int id)
        {
            return submissionManager.ReadAllRejectedMemberRanked(id);
        }

        public RankedSubmission[] ReadAllApprovedGameRanked(int id)
        {
            return submissionManager.ReadAllApprovedGameRanked(id);
        }

        public RankedSubmission[] ReadAllApprovedGameRankedSorted(int id)
        {
            return submissionManager.ReadAllApprovedGameRankedSorted(id);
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
            int rank = 0;
            if (submission != null)
            {
                int gameId = submission.Game.ID;
                TimeOnly time = submission.TotalTime;
                List<RankedSubmission> submissions = ReadAllApprovedGameRankedSorted(gameId).ToList();
                submission.Rank = submissions.Count + 1;

                for (int i = 0; i < submissions.Count; i++)
                {
                    if (submissions[i].TotalTime >= time)
                    {
                        rank = submissions[i].Rank;

                        for (int j = i; j < submissions.Count; j++)
                        {
                            submissions[j].Rank++;
                            submissionManager.UpdateRanked(submissions[j]);
                        }
                    }
                }
            }
            return rank;
        }

        public int PredictRank(RankedSubmission submission)
        {
            int rank = 0;
            if (submission != null)
            {
                
                int gameId = submission.Game.ID;
                TimeOnly time = submission.TotalTime;
                List<RankedSubmission> submissions = ReadAllApprovedGameRankedSorted(gameId).ToList();
                submission.Rank = submissions.Count + 1;

                for (int i = 0; i < submissions.Count; i++)
                {
                    if (submissions[i].TotalTime >= time)
                    {
                        rank = submissions[i].Rank;
                    }
                }
            }
            return rank;
        }

    }
}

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
            return submissionManager.Create(submission);
        }

        public bool Create(UnrankedSubmission submission)
        {
            return submissionManager.Create(submission);
        }

        public Submission[] ReadAllMember(int id)
        {
            return submissionManager.ReadAllMember(id);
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
            return submissionManager.UpdateRanked(submission);
        }

        public bool Delete(Submission submission)
        {
            return submissionManager.Delete(submission);
        }

        public bool DeleteAll(User user)
        {
            return submissionManager.DeleteAll(user);
        }

        public bool DeleteAll(Game game)
        {
            return submissionManager.DeleteAll(game);
        }

        public void CalculateRank(RankedSubmission submission)
        {
            int gameId = submission.Game.ID;
            TimeOnly time = submission.TotalTime;
            List<RankedSubmission> submissions = ReadAllApprovedGameRankedSorted(gameId).ToList();
            submission.Rank = submissions.Count + 1;
           
            for (int i = 0; i < submissions.Count; i++)
            {
                if (submissions[i].TotalTime > time) 
                {
                    int rank = submissions[i].Rank;

                    for (int j = i; j < submissions.Count; j++)
                    {
                        submissions[j].Rank++;
                    }

                    submission.Rank = rank;
                }
            }
        }

    }
}

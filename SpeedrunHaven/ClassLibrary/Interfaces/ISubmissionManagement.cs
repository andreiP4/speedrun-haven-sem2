using ClassLibrary.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Interfaces
{
    public interface ISubmissionManagement
    {
        public bool Create(RankedSubmission submission);
        public bool Create(UnrankedSubmission submission);
        public Submission[] ReadAllMember(int id);
        public RankedSubmission ReadRanked(int id);
        public RankedSubmission[] ReadAllRanked();
        public RankedSubmission[] ReadAllPendingRanked();
        public RankedSubmission[] ReadAllApprovedRanked();
        public RankedSubmission[] ReadAllRejectedRanked();
        public RankedSubmission[] ReadAllPendingMemberRanked(int id);
        public RankedSubmission[] ReadAllApprovedMemberRanked(int id);
        public RankedSubmission[] ReadAllRejectedMemberRanked(int id);
        public RankedSubmission[] ReadAllApprovedGameRanked(int id);
        public RankedSubmission[] ReadAllApprovedGameRankedSorted(int id);
        public UnrankedSubmission[] ReadAllUnranked();
        public UnrankedSubmission[] ReadAllMemberUnranked(int id);
        public UnrankedSubmission[] ReadAllGameUnranked(int id);
        public bool UpdateRanked(RankedSubmission submission);
        public bool Delete(Submission submission);
        public bool DeleteAll(User user);
        public bool DeleteAll(Game game);
    }
}

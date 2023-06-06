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
        public RankedSubmission[] ReadAllRanked(string query);
        public RankedSubmission[] ReadAllMemberRanked(int id, string query);
        public RankedSubmission[] ReadAllApprovedGameRanked(int id, string query);
        public RankedSubmission[] ReadAllPendingSearch(string username, string platform, string game);
		public RankedSubmission[] ReadAllApprovedSearch(string username, string platform, string game);
		public UnrankedSubmission[] ReadAllUnranked();
        public UnrankedSubmission[] ReadAllMemberUnranked(int id);
        public UnrankedSubmission[] ReadAllGameUnranked(int id);
        public bool UpdateRanked(RankedSubmission submission);
        public bool Delete(Submission submission);
        public bool DeleteAll(User user);
        public bool DeleteAll(Game game);
    }
}

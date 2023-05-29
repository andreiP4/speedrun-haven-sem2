using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.BLL
{
    public abstract class Strategy
    {
        public abstract string Filter();

    }

    public class FilterRanked : Strategy
    {
        public override string Filter()
        {
            return "SELECT * FROM Submission WHERE Link IS NOT NULL";
        }
    }

    public class FilterPending : Strategy
    {
        public override string Filter()
        {
            return "SELECT * FROM Submission WHERE PendingState = 1";
        }
    }

    public class FilterApproved : Strategy
    {
        public override string Filter()
        {
            return "SELECT * FROM Submission WHERE ApprovedState = 1";
        }
    }

    public class FilterRejected : Strategy
    {
        public override string Filter()
        {
            return "SELECT * FROM Submission WHERE PendingState = 0 AND ApprovedState = 0";
        }
    }

    public class FilterPendingMember : Strategy
    {
        public override string Filter()
        {
            return "SELECT * FROM Submission WHERE MemberID = @memberId AND PendingState = 1";
        }
    }

    public class FilterApprovedMember : Strategy
    {
        public override string Filter()
        {
            return "SELECT * FROM Submission WHERE MemberID = @memberId AND ApprovedState = 1";
        }
    }

    public class FilterRejectedMember : Strategy
    {
        public override string Filter()
        {
            return "SELECT * FROM Submission WHERE MemberID = @memberId AND ApprovedState = 0 AND PendingState = 0";
        }
    }

    public class FilterApprovedGame : Strategy
    {
        public override string Filter()
        {
            return "SELECT * FROM Submission WHERE GameID = @gameId AND ApprovedState = 1";
        }
    }

    public class FilterApprovedGameSorted : Strategy
    {
        public override string Filter()
        {
            return "SELECT * FROM Submission WHERE GameID = @gameId AND ApprovedState = 1 ORDER BY Rank";
        }
    }
}

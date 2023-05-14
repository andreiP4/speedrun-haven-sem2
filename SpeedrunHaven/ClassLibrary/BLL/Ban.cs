using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.BLL
{
	public class Ban
	{
		public int Id { get; private set; }
		public DateOnly StartDate { get; private set; }
		public DateOnly EndDate { get; private set; }
		public string Reason { get; private set; }
		public User Member { get; private set; }
		public User Admin { get; private set; }

		public Ban(DateOnly startDate, DateOnly endDate, string reason, User member, User admin)
		{
			StartDate = startDate;
			EndDate = endDate;
			Reason = reason;
			Member = member;
			Admin = admin;
		}

		public Ban(int id, DateOnly startDate, DateOnly endDate, string reason, User member, User admin) 
		{
			Id = id;
            StartDate = startDate;
            EndDate = endDate;
            Reason = reason;
            Member = member;
            Admin = admin;
        }
	}
}

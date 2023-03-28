using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary.BLL;

namespace ClassLibrary.Interfaces
{
	interface IMemberDAL
	{
		void Create(Member member);
		IEnumerable<Member> Read();
		void Update(Member member);
		void Delete(Member member);
		Member LoginUsername(string username, string password);
		Member LoginEmail(string email, string password);
		
	}
}

using ClassLibrary.DAL;
using ClassLibrary.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Controllers
{
	public class UserController
	{
		private AdminDAL _adminDAL = new();
		private MemberDAL _memberDAL = new();
		private List<Admin> _admins = new();
		private List<Member> _members = new();
		public UserController(AdminDAL adminDAL)
		{
			_adminDAL = adminDAL;
			foreach (Admin admin in _adminDAL.ReadAll())
			{
				Add(admin);
			}
		}

		public UserController(MemberDAL memberDAL)
		{
			_memberDAL = memberDAL;
			foreach (Member member in _memberDAL.ReadAll())
			{
				Add(member);
			}
		}

		public void Add(Admin admin)
		{
			_admins.Add(admin);
		}

		public void Add(Member member)
		{
			_members.Add(member);
		}

		public void Remove(Member member) 
		{
			_members.Remove(member);
		}

		public Admin[] GetAllAdmins()
		{
			return _admins.ToArray();
		}

		public Member[] GetAllMembers()
		{
			return _members.ToArray();
		}

		public Member GetMemberFromUsername(string username)
		{
			foreach (Member member in _members)
			{
				if (member.Username == username) return member;
			}
			return null;
		}
	}
}

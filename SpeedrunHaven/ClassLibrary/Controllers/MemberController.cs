using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibrary.BLL;

namespace ClassLibrary.Controllers
{
    public class MemberController
    {
        private List<Member> _members = new();
        private Member LoggedInMember { get; set; }

        public MemberController()
        {
            LoggedInMember = new();
        }

        public void Add(Member member)
        {
            _members.Add(member);
        }

        public Member Get(string username)
        {
            foreach (Member member in _members)
            {
                if (member.Username == username) return member;
            }
            return null;
        }

        public Member[] GetAll()
        {
            return _members.ToArray();
        }

        public void LogInMember(Member member)
        {
            LoggedInMember = member;
        }

        public Member GetLoggedInMember()
        {
            return LoggedInMember;
        }
    }
}

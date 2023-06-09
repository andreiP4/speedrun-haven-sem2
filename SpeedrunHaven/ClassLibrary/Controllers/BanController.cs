using ClassLibrary.BLL;
using ClassLibrary.DAL;
using ClassLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Controllers
{
    public class BanController
    {
        private IBanManagement banManager;

        public BanController(IBanManagement _banManager)
        {
            banManager = _banManager;
        }

        public bool Create(Ban ban)
        {
            if (ban != null)
            {
                foreach (Ban ban1 in ReadAll())
                {
                    if (ban.StartDate == ban1.StartDate && ban.EndDate == ban1.EndDate && ban.Reason == ban1.Reason && ban.Member.Id == ban1.Member.Id && ban.Admin.Id == ban1.Admin.Id)
                        return false;
                }
                    return banManager.Create(ban);
            }
            return false;
        }

        public Ban[] ReadAll()
        {
            return banManager.ReadAll();
        }

        public Ban[] ReadAll(int id)
        {
            return banManager.ReadAll(id);
        }

        public Ban[] ReadAllSearch(string search)
        {
            return banManager.ReadAllSearch(search);
        }

        public bool Update(Ban ban)
        {
            if (ban != null)
                return banManager.Update(ban);
            return false;
        }
        public bool Delete(Ban ban)
        {
            if (ban != null)
            {
                return banManager.Delete(ban);
            }
            return false;
        }

        public bool DeleteAll(int id)
        {
            if (id > 0)
                return banManager.DeleteAll(id);
            return false;
        }

        public bool UnbanUser(User user)
        {
            foreach(Ban ban in ReadAllSearch(user.Username)) 
            { 
                if (ban.Member == user && ban.EndDate < DateOnly.FromDateTime(DateTime.Now))
                {
                    return true;
                }
            }
            return false;
        }
    }
}

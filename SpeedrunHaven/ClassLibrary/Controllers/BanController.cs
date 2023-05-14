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
            return banManager.Create(ban);
        }

        public Ban[] ReadAll()
        {
            return banManager.ReadAll();
        }

        public Ban[] ReadAll(int id)
        {
            return banManager.ReadAll(id);
        }

        public bool Update(Ban ban)
        {
            return banManager.Update(ban);
        }
        public bool Delete(Ban ban)
        {
            return banManager.Delete(ban);
        }

        public bool DeleteAll(int id)
        {
            return banManager.DeleteAll(id);
        }
    }
}

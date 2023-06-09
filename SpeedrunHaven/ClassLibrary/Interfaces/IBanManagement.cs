using ClassLibrary.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Interfaces
{
    public interface IBanManagement
    {
        public bool Create(Ban ban);
        public Ban[] ReadAll();
        public Ban[] ReadAllSearch(string search);  
    }
}

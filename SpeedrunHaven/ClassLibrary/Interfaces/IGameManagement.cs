using ClassLibrary.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Interfaces
{
    public interface IGameManagement
    {
        public bool Create(Game game);
        public bool Delete(Game game);
        public Game[] ReadAll();

    }
}

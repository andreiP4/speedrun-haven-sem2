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
        public Game? ReadById(int id);
        public Game[] ReadAll();
        public Game[] ReadOnePage(int page);
        public Game[] ReadOnePageByName(int page, string name);
        public Game[] ReadAllByName(string name);
        public Game[] ReadAllByCompany(string company);
        public Game[] ReadAllSearch(string game, string company);

		public bool Update(Game game);  
        public bool Delete(Game game);
        public int GetTotalPages(int pagesize);
        public int GetTotalPagesByName(int pagesize, string search);
        public bool UserPlayedBefore(User user, Game game);

	}
}

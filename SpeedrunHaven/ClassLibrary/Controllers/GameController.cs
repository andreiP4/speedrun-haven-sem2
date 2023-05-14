using ClassLibrary.BLL;
using ClassLibrary.DAL;
using ClassLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Controllers
{
    public class GameController
    {
        private IGameManagement gameManager;
        public GameController(IGameManagement _gameManager)
        {
            gameManager = _gameManager;
        }

        public bool Create(Game game)
        {
            return gameManager.Create(game);
        }

        public Game[] ReadAll()
        {
            return gameManager.ReadAll();
        }

        public Game[] ReadOnePage(int page)
        {
            return gameManager.ReadOnePage(page);
        }

        public Game? ReadByID(int id)
        {
            return gameManager.ReadById(id);
        }

        public Game[] ReadAllByName(string name)
        {
            return gameManager.ReadAllByName(name);
        }

        public Game[] ReadAllByCompany(string company)
        {
            return gameManager.ReadAllByCompany(company);
        }

        public bool Update(Game game)
        {
            return gameManager.Update(game);
        }
        
        public bool Delete(Game game)
        {
            return gameManager.Delete(game);
        }
    }
}

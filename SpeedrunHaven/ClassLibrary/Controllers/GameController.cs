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
        private IGameManagement gameManager = new GameDAL();
        public GameController()
        {
        }

        public void Create(Game game)
        {
            gameManager.Create(game);
        }

        public void Delete(Game game)
        {
            gameManager.Delete(game);
        }

        public Game[] ReadAll()
        {
            return gameManager.ReadAll();
        }

        public Game GetByID(int id)
        {
            foreach (Game game in ReadAll())
            {
                if (game.ID == id) return game;
            }
            return null;
        }
    }
}

using ClassLibrary.BLL;
using ClassLibrary.DAL;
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
        private GameDAL _gameDAL = new();
        private List<Game> _games = new();
        public GameController(GameDAL gameDAL)
        {
            _gameDAL = gameDAL;
            foreach (Game game in _gameDAL.ReadAll())
            {
                Add(game);
            }
        }

        public void Add(Game game)
        {
            _games.Add(game);
        }

        public void Remove(Game game)
        {
            _games.Remove(game);
        }

        public Game[] GetAll()
        {
            return _games.ToArray();
        }

        public Game GetByID(int id)
        {
            foreach (Game game in _games)
            {
                if (game.ID == id) return game;
            }
            return null;
        }
    }
}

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
            if (game != null)
            {
                foreach (Game game1 in ReadAll())
                {
                    if (game.ReleaseDate == game1.ReleaseDate && game.BestTime == game1.BestTime && game.TotalTime == game1.TotalTime && game.Name == game1.Name && game.Company == game1.Company && game.Genres == game1.Genres && game.Platforms == game1.Platforms && game.NumberOfPlayers == game1.NumberOfPlayers && game.NumberOfRuns == game1.NumberOfRuns && game.TrailerLink == game1.TrailerLink && game.PictureLink == game1.PictureLink && game.BackgroundPictureLink == game1.BackgroundPictureLink)
                    return false;    
                }
                return gameManager.Create(game);
            }
            return false;
        }

        public Game[] ReadAll()
        {
            return gameManager.ReadAll();
        }

        public Game[] ReadOnePage(int page)
        {
            return gameManager.ReadOnePage(page);
        }

        public Game[] ReadOnePageByName(int page, string name)
        {
            return gameManager.ReadOnePageByName(page, name);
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

		public Game[] ReadAllSearch(string game, string company)
        {
            return gameManager.ReadAllSearch(game, company);
        }


		public bool Update(Game game)
        {
            if (game != null && ReadByID(game.ID) != null)
                return gameManager.Update(game);
            return false;
        }
        
        public bool Delete(Game game)
        {
            if (game != null && ReadByID(game.ID) != null)
            {
                return gameManager.Delete(game);
            }
            return false;
        }
        public int GetTotalPages(int pagesize)
        {
            return gameManager.GetTotalPages(pagesize);
        }
		public int GetTotalPagesByName(int pagesize, string search)
        {
            return gameManager.GetTotalPagesByName(pagesize, search);
        }

		public bool UserPlayedBefore(User user, Game game)
        {
            return gameManager.UserPlayedBefore(user, game);
        }

	}
}

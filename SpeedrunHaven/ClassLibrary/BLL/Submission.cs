using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.BLL
{
	public class Submission
	{
		public int Id { get; private set; }	
		public User User { get; private set; }
		public Game Game { get; private set; }
		public DateOnly Date { get; private set; }
		public TimeOnly TotalTime { get; private set; }
		public EnumPlatform Platform { get; private set; }
		

		public Submission()
		{

		}

		public Submission(User user, Game game, DateOnly date, TimeOnly time, EnumPlatform platform)
		{
			User = user;
			Game = game;
			Date = date;
			TotalTime = time;
			Platform = platform;
		}

        public Submission(int id, User user, Game game, DateOnly date, TimeOnly time, EnumPlatform platform)
        {
			Id = id;
            User = user;
            Game = game;
            Date = date;
            TotalTime = time;
            Platform = platform;
        }

    }
}

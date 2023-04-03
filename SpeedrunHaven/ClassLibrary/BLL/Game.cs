using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.BLL
{
	public class Game
	{
		private List<EnumGenre> _genres = new();
		private List<EnumPlatform> _platforms = new();
		public int ID { get; set; }
		public string Name { get; set; }
		public string Company { get; set; }
		public DateTime ReleaseDate { get; set; }
		public string Genres { get; set; }
		public string Platforms { get; set; }
		public string TrailerLink { get; set; }
		public int NumberOfRuns { get; set; }
		public int NumberOfPlayers { get; set; }
		public string BestTime { get; set; }
		public string TotalTime { get; set; }

		public Game(int id, string name, string company, DateTime releaseDate, string trailerLink, string genres, string platforms)
		{
			ID = id;
			Name = name;
			Company = company;
			ReleaseDate = releaseDate;
			TrailerLink = trailerLink;
			Genres = genres;
			Platforms = platforms;
			NumberOfRuns = 0;
			NumberOfPlayers = 0;
			BestTime = TimeOnly.MinValue.ToString();
			TotalTime = TimeOnly.MinValue.ToString();
		}

		public Game(string name, string company, DateTime releaseDate, string trailerLink, string genres, string platforms)
		{
			Name = name;
			Company = company;
			ReleaseDate = releaseDate;
			TrailerLink = trailerLink;
			Genres = genres;
			Platforms = platforms;
			NumberOfRuns = 0;
			NumberOfPlayers = 0;
			BestTime = TimeOnly.MinValue.ToString();
			TotalTime = TimeOnly.MinValue.ToString();
		}
	}
}

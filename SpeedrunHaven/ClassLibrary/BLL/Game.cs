using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.BLL
{
	public class Game
	{
		public int ID { get; set; }
		public string Name { get; set; }
		public string Company { get; set; }
		public DateOnly ReleaseDate { get; set; }
		public string Genres { get; set; }
		public string Platforms { get; set; }
		public string TrailerLink { get; set; }
		public int NumberOfRuns { get; set; }
		public int NumberOfPlayers { get; set; }
		public TimeOnly BestTime { get; set; }
		public TimeOnly TotalTime { get; set; }
		public string PictureLink { get; set; }

		public Game(int id, string name, string company, DateOnly releaseDate, string trailerLink, int noOfRuns, int noOfPlayers, TimeOnly bestTime, TimeOnly totalTime, string genres, string platforms, string pictureLink)
		{
			ID = id;
			Name = name;
			Company = company;
			ReleaseDate = releaseDate;
			TrailerLink = trailerLink;
			Genres = genres;
			Platforms = platforms;
			NumberOfRuns = noOfRuns;
			NumberOfPlayers = noOfPlayers;
			BestTime = bestTime;
			TotalTime = totalTime;
			PictureLink = pictureLink;
		}

		public Game(string name, string company, DateOnly releaseDate, string trailerLink, string genres, string platforms, string pictureLink)
		{
			Name = name;
			Company = company;
			ReleaseDate = releaseDate;
			TrailerLink = trailerLink;
			Genres = genres;
			Platforms = platforms;
			NumberOfRuns = 0;
			NumberOfPlayers = 0;
			BestTime = TimeOnly.MinValue;
			TotalTime = TimeOnly.MinValue;
			PictureLink = pictureLink;
		}
	}
}

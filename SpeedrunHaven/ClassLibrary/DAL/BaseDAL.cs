using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace ClassLibrary.DAL
{
	public class BaseDAL
	{
		protected const string CONNECTION_STRING = "Server = mssqlstud.fhict.local; Database = dbi501708_sprhaven; User Id = dbi501708_sprhaven; Password = speedrunhaven2023;";

		protected BaseDAL()
		{

		}
	}
}

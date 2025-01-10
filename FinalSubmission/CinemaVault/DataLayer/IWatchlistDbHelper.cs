using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
	public interface IWatchlistDbHelper
	{
		public void AddWatchlist(int userId);
		public int GetWatchlistIdForUser(int userId);
		public void AddContentToWatchlist(int contentId, int userId);
		public Watchlist GetWatchlistForUser(int userId);
		public bool ContentIsAddedByUser(int userId, int contentId);
		public void RemoveContentFromWatchlist(int userId, int contentId);
		public Content[] GetTopContent();


    }
}

using DataLayer;
using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
	public class WatchlistManager
	{
		private IWatchlistDbHelper watchlistDbHelper;
		public WatchlistManager(IWatchlistDbHelper watchlistDbHelper) 
		{
			this.watchlistDbHelper = watchlistDbHelper;
		}
		public void AddWatchlist(int userId)
		{
			watchlistDbHelper.AddWatchlist(userId);
		}
		public int GetWatchlistIdForUser(int userId)
		{
			return watchlistDbHelper.GetWatchlistIdForUser(userId);
		}
		public void AddContentToWatchlist(int contentId, int userId)
		{
			watchlistDbHelper.AddContentToWatchlist(contentId, userId);
		}
		public Watchlist GetWatchlistForUser(int userId)
		{
			return watchlistDbHelper.GetWatchlistForUser(userId);
		}
		public bool ContentIsAddedByUser(int userId, int contentId)
		{
			return watchlistDbHelper.ContentIsAddedByUser(userId, contentId);
		}

		public void RemoveContentFromWatchlist(int userId, int contentId)
		{
			watchlistDbHelper.RemoveContentFromWatchlist(userId, contentId);
		}
		
	}
}

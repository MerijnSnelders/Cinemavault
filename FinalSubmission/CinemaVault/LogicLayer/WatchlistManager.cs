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
			userIdCheck(userId);
            watchlistDbHelper.AddWatchlist(userId);
		}
		public int GetWatchlistIdForUser(int userId)
		{
			userIdCheck(userId);
            return watchlistDbHelper.GetWatchlistIdForUser(userId);
		}
		public void AddContentToWatchlist(int contentId, int userId)
		{
			userIdCheck(userId);
			contentIdCheck(contentId);
            watchlistDbHelper.AddContentToWatchlist(contentId, userId);
		}
		public Watchlist GetWatchlistForUser(int userId)
		{
			userIdCheck(userId);
            return watchlistDbHelper.GetWatchlistForUser(userId);
		}
		public bool ContentIsAddedByUser(int userId, int contentId)
		{
			userIdCheck(userId);
			contentIdCheck(contentId);
			return watchlistDbHelper.ContentIsAddedByUser(userId, contentId);
		}

		public void RemoveContentFromWatchlist(int userId, int contentId)
		{
            userIdCheck(userId);
            contentIdCheck(contentId);
            watchlistDbHelper.RemoveContentFromWatchlist(userId, contentId);
		}
		public void userIdCheck(int userId)
		{
            if (userId <= 0)
            {
                throw new ArgumentOutOfRangeException("userId cant be lower or equal to zero");
            }
        }
        public void contentIdCheck(int contentId)
        {
            if (contentId <= 0)
            {
                throw new ArgumentOutOfRangeException("contentId cant be lower or equal to zero");
            }
        }
    }
}

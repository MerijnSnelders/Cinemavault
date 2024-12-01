using DataLayer;
using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTest.FakeDbHelpers
{
    public class FakeWatchlistDbHelper : IWatchlistDbHelper
    {
        List<Watchlist> watchlists;
        public FakeWatchlistDbHelper()
        {
            watchlists = new List<Watchlist>();
        }
        public void AddWatchlist(int userId)
        {
            watchlists.Add(new Watchlist(watchlists.Count + 1, userId, new Content[0]));
        }
        public int GetWatchlistIdForUser(int userId)
        {
            foreach (Watchlist watchlist in watchlists)
            {
                if (watchlist.UserId == userId)
                {
                    return watchlist.Id;
                }
            }
            return -1;
        }
        // change to Content class not content id
        public void AddContentToWatchlist(int contentId, int userId)
        {
            int watchlistId = GetWatchlistIdForUser(userId);
            List<Content> contentList = new List<Content>();
            int index = 0;
            foreach (Watchlist watchlist in watchlists)
            {
                if (watchlistId == watchlist.Id)
                {
                    foreach (Content content in watchlist.Contents)
                    {
                        contentList.Add(content);
                        
                    }
                    break;
                }
                index++;
            }
            //contentList.Add(selectedContent);
            if (contentId == 1 || contentId == 3)
            {
                contentList.Add(new Movie(contentId, "", "", "", DateTime.Now, "", TimeSpan.MaxValue));
            }
            else
            {
                contentList.Add(new Serie(contentId, "", "", "", DateTime.Now, 4, 4));
            }
            
            watchlists.RemoveAt(index);
            watchlists.Add(new Watchlist(watchlistId, userId, contentList.ToArray()));
        }
        public Watchlist GetWatchlistForUser(int userId)
        {
            foreach(Watchlist watchlist in watchlists)
            {
                if(watchlist.UserId == userId)
                {
                    return watchlist;
                }
            }
            return null;
        }
        public bool ContentIsAddedByUser(int userId, int contentId)
        {
            foreach (Watchlist watchlist in watchlists)
            {
                if(watchlist.UserId == userId)
                {
                    foreach(Content content in watchlist.Contents)
                    {
                        if(content.ContentId == contentId)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }
        public void RemoveContentFromWatchlist(int userId, int contentId)
        {
            int watchlistId = GetWatchlistIdForUser(userId);
            List<Content> contentList = new List<Content>();
            int removeIndex = 0;
            int index = 0;
            foreach(Watchlist watchlist in watchlists)
            {
                if(watchlist.Id == watchlistId)
                {
                    for(int i = 0; i < watchlist.Contents.Length; i++)
                    {
                        if (watchlist.Contents[i].ContentId == contentId)
                        {
                            removeIndex = i;
                        }
                        contentList.Add(watchlist.Contents[i]);
                    }
                    break;
                }
                index++;
            }
            contentList.RemoveAt(removeIndex);
            watchlists.RemoveAt(index);
            watchlists.Add(new Watchlist(watchlistId, userId, contentList.ToArray()));
            

        }
        public Content[] GetTopContent()
        {
            return null;
        }

    }
}

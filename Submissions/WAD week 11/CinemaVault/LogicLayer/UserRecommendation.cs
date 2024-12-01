using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace LogicLayer
{
    public class UserRecommendation : IRecommendationSystem
    {
        private User currentUser;
        private UserManager userManager;
        private ContentManager contentManager;
        private WatchlistManager watchlistManager;
        public UserRecommendation(UserManager userManager, ContentManager contentManager, WatchlistManager watchlistManager)
        {
            this.userManager = userManager;
            this.contentManager = contentManager;
            this.watchlistManager = watchlistManager;
        }
        public Content[] RecommendContent(int userId)
        {
            List<Content> recommendedContent = new List<Content>();    
            currentUser = userManager.GetUser(userId);
            Watchlist currentUserWatchlist = watchlistManager.GetWatchlistForUser(currentUser.Id);
            foreach(User otherUser in userManager.GetAllUsers())
            {
                if(otherUser.Id != userId)
                {
                    Watchlist otherUserWatchList = watchlistManager.GetWatchlistForUser(otherUser.Id);

                    if(hasCommenContent(currentUserWatchlist, otherUserWatchList))
                    {
                        foreach(Content otherUserContent in otherUserWatchList.Contents)
                        {
                            bool alreadyInWatchList = false;
                            foreach(Content currentUserContent in currentUserWatchlist.Contents)
                            {
                                if(currentUserContent.ContentId == otherUserContent.ContentId)
                                {
                                    alreadyInWatchList = true;
                                }
                            }
                            if (!alreadyInWatchList)
                            {
                                recommendedContent.Add(otherUserContent);
                            }
                        }
                    }
                }
            }
            return recommendedContent.Distinct().ToArray();
        }
        private bool hasCommenContent(Watchlist currentUserWatchList, Watchlist otherUserWatchlist)
        {
            foreach(Content content in currentUserWatchList.Contents)
            {
                foreach(Content otherContent in otherUserWatchlist.Contents)
                {
                    if(content.ContentId == otherContent.ContentId)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public Content[] sRecommendContent(int userId)
        {
            List<Content> recommendedContent = new List<Content>();
            currentUser = userManager.GetUser(userId);
            Watchlist currentUserWatchlist = watchlistManager.GetWatchlistForUser(currentUser.Id);
            HashSet<Content> userContentSet = new HashSet<Content>(currentUserWatchlist.Contents);
            Dictionary<int, int> selectedContent = new Dictionary<int, int>();
            foreach(User otherUser in userManager.GetAllUsers())
            {
                Watchlist otherUserWatchlist = watchlistManager.GetWatchlistForUser(otherUser.Id);
                HashSet<Content> otherContentSet = new HashSet<Content>(otherUserWatchlist.Contents);
                var i = userContentSet.Intersect(otherContentSet).Count();
                if(i != 0)
                {
                    otherContentSet.ExceptWith(userContentSet);
                    foreach(Content content in otherContentSet)
                    {
                        if (selectedContent.ContainsKey(content.ContentId))
                        {
                            selectedContent[content.ContentId] += i;
                        }
                        else
                        {
                            selectedContent.Add(content.ContentId, i);
                        }
                    }
                }

            }
            List<KeyValuePair<int, int>> sortedDictionary = new List<KeyValuePair<int, int>>(selectedContent);

            // Sort the list by values in descending order
            sortedDictionary.Sort((pair1, pair2) => pair2.Value.CompareTo(pair1.Value));
            List<Content> list = new();
            foreach (var item in sortedDictionary)
            {
                list.Add(contentManager.GetContent(item.Key));
                if(list.Count > 3)
                {
                    break;
                }
            }
            return list.ToArray();
        }
    }
}

using DataLayer;
using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class RecommendationSystem
    {
        private IUserDbHelper userDbHelper;
        private IWatchlistDbHelper watchlistDbHelper;
        public RecommendationSystem(IUserDbHelper userDbHelper, IWatchlistDbHelper watchlistDbHelper) 
        {
            this.userDbHelper = userDbHelper;
            this.watchlistDbHelper = watchlistDbHelper;
        }
        // Method to recommend content to the user based on similar users' watchlists
        public Content[] RecommendContent(int currentUserId)
        {
            User currentUser = userDbHelper.GetUser(currentUserId);

            Watchlist currentUserWatchlist = watchlistDbHelper.GetWatchlistForUser(currentUserId);

            List<Content> currentUserContent = currentUserWatchlist.Contents.ToList();

            List<Content> recommendations = new List<Content>();

            // Find similar users who have at least one content in common
            foreach (var user in userDbHelper.GetAllUsers())
            {
                if (user.Id != currentUser.Id)
                {
                    // add user preferences
                    Watchlist otherUserWatchlist = watchlistDbHelper.GetWatchlistForUser(user.Id);
                    

                    if (HasCommonContent(currentUserContent, otherUserWatchlist.Contents.ToList()))
                    {
                        foreach (Content content in otherUserWatchlist.Contents)
                        {
                            if (currentUser.PreferencesEnabled)
                            {
                                if (!currentUser.GenrePreferences.Contains(content.Genre))
                                {
                                    break;
                                }
                            }
                            bool isAlreadyInWatchlist = false;

                            foreach (Content currentContent in currentUserContent)
                            {
                                if (currentContent.ContentId == content.ContentId)
                                {
                                    isAlreadyInWatchlist = true;
                                    break;
                                }
                            }

                            if (!isAlreadyInWatchlist)
                            {
                                recommendations.Add(content);
                            }
                        }
                    }
                }
            }
            return recommendations.Distinct().ToArray(); // Distinct ensure no duplicate content
        }

        private bool HasCommonContent(List<Content> currentUserWatchlistContent, List<Content> otherUserWatchlistContent)
        {
            foreach (Content currentUsercontent in currentUserWatchlistContent)
            {
                foreach (Content otherUsercontent in otherUserWatchlistContent)
                {
                    if (currentUsercontent.ContentId == otherUsercontent.ContentId)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public Content[] GetMostedLikedContent()
        {
            return watchlistDbHelper.GetTopContent();
        }
    }
}

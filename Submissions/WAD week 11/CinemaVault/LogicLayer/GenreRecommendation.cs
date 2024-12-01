using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class GenreRecommendation : IRecommendationSystem
    {
        private User currentUser;
        private UserManager userManager;
        private ContentManager contentManager;
        public GenreRecommendation(UserManager userManager, ContentManager contentManager) 
        {
            this.userManager = userManager;
            this.contentManager = contentManager;
        }
        public Content[] RecommendContent(int userId)
        {
            List<Content> recommendations = new List<Content>();
            currentUser = userManager.GetUser(userId);
            foreach(Content content in  contentManager.GetAllContent())
            {
                if (currentUser.GenrePreferences.Contains(content.Genre))
                {
                    recommendations.Add(content);
                }
            }
            return recommendations.Distinct().ToArray();
        }
        public Content[] sRecommendContent(int userId)
        {
            return null;
        }
    }
}

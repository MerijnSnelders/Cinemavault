using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class MixerRecommendation : IRecommendationSystem
    {
        private IRecommendationSystem[] recommendationSystems;
        public MixerRecommendation(IRecommendationSystem[] recommendationSystems) 
        {
            this.recommendationSystems = recommendationSystems;
        }
        public Content[] RecommendContent(int userId)
        {
            List<HashSet<Content>> listOfHashSets = new List<HashSet<Content>>();
            foreach (IRecommendationSystem recommendationSystem in recommendationSystems)
            {
                HashSet<Content> content = new HashSet<Content>(recommendationSystem.RecommendContent(userId));
                listOfHashSets.Add(content);
            }

            // Start with the first HashSet
            HashSet<Content> result = new HashSet<Content>(listOfHashSets[0]);

            // Find the intersection (common items) of all HashSets
            foreach (var hashSet in listOfHashSets.Skip(1))
            {
                result.IntersectWith(hashSet); // Use UnionWith if you want all unique items instead of common
            }

            return result.ToArray();
        }
    }
}

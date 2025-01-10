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
            try
            {
                List<HashSet<Content>> listOfHashSets = new List<HashSet<Content>>();
                foreach (IRecommendationSystem recommendationSystem in recommendationSystems)
                {
                    HashSet<Content> content = new HashSet<Content>(recommendationSystem.RecommendContent(userId));
                    listOfHashSets.Add(content);
                }
                HashSet<Content> result = new HashSet<Content>(listOfHashSets[0]);

                foreach (var hashSet in listOfHashSets.Skip(1))
                {
                    result.IntersectWith(hashSet);
                }
                return result.ToArray();
            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }           
        }
    }
}

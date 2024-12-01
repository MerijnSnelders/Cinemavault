using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public interface IRecommendationSystem
    {
        public Content[] RecommendContent(int userId);
        public Content[] sRecommendContent(int userId);
    }

}

using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public interface ISerieDbHelper
    {
        public void AddSerie(Serie serie, int contentId);
        public void DeleteSerie(Serie serie);
        public List<string> GetSerie(int id);
        public void UpdateSerie(int contentId, int Seasons, int Episodes);
    }
}

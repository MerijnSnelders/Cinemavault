using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public class ProfileDTO
    {
        public ProfileDTO() { }
        public User user { get; set; }
        public string[] allGenres { get; set; }
        public bool IsChecked { get; set; }
        public List<string> SelectedGenres { get; set; } = new List<string>();
    }
}

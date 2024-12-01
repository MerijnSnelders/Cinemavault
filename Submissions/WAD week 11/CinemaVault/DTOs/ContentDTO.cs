using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public class ContentDTO
    {
        public ContentDTO() { }
        
        public Content content { get; set; }
		[Required]
		public string Review { get; set; }
        public Review[] reviews { get; set; }
        public bool HasReviews  { get; set; }
        public int currrentUserId { get; set; }
        public bool IsAddedToWatchlist { get; set; }
	}
}

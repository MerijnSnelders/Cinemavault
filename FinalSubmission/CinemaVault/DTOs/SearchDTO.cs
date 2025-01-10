using DataLayer.Entitys;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public class SearchDTO
    {
        public SearchDTO() { }
        public string? Query { get; set; }
        public bool IsLongForm { get; set; } = true;
        public bool IsShortForm { get; set; } = true;
        public Content[] contents { get; set; }
        public int PageSize { get; set; } = 3; // Aantal resultaten per pagina
        public int PageNumber { get; set; } = 1; // Huidige pagina
    }
}

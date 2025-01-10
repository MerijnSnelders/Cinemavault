using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Entitys
{
    public class Watchlist
    {
        private int id;
        private int userId;
        private List<Content> contents;
        public Watchlist(int id, int userId, Content[] contents) 
        {
            this.id = id;
            this.userId = userId;
            this.contents = contents.ToList();
        }
        public int Id { get { return id; } }
        public int UserId { get { return userId; } }
        public Content[] Contents { get {  return contents.ToArray(); } }
    }
}

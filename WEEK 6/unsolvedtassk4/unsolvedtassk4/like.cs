using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtassk4
{
    public class Like
    {
        public string LikedBy { get; set; }
        public DateTime LikedAt { get; set; }

        public Like(string likedBy)
        {
            LikedBy = likedBy;
            LikedAt = DateTime.Now;
        }

        public void DisplayLike()
        {
            Console.WriteLine($"   Liked by {LikedBy} at {LikedAt.ToShortTimeString()}");
        }
    }

}

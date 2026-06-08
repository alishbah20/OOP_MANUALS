using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtassk4
{
    public class Comment
    {
        public string CommenterName { get; set; }
        public string Content { get; set; }
        public DateTime CommentedAt { get; set; }

        public Comment(string commenterName, string content)
        {
            CommenterName = commenterName;
            Content = content;
            CommentedAt = DateTime.Now;
        }

        public void DisplayComment()
        {
            Console.WriteLine($"   {CommenterName}: \"{Content}\" ({CommentedAt.ToShortTimeString()})");
        }
    }

}

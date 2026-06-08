using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtassk4
{
    public class Post
    {
        private static int nextId = 1;
        public int PostId { get; private set; }
        public string Author { get; set; }
        public string Content { get; set; }
        public DateTime PostedAt { get; set; }
        private List<Comment> comments;
        private List<Like> likes;

        public Post(string author, string content)
        {
            PostId = nextId++;
            Author = author;
            Content = content;
            PostedAt = DateTime.Now;
            comments = new List<Comment>();
            likes = new List<Like>();
        }

        public void AddComment(string commenterName, string content)
        {
            Comment newComment = new Comment(commenterName, content);
            comments.Add(newComment);
            Console.WriteLine($"Comment added to post {PostId} by {commenterName}");
        }

        public void AddLike(string likedBy)
        {
            if (!likes.Exists(l => l.LikedBy == likedBy))
            {
                Like newLike = new Like(likedBy);
                likes.Add(newLike);
                Console.WriteLine($" {likedBy} liked post {PostId}");
            }
            else
            {
                Console.WriteLine($"{likedBy} already liked this post");
            }
        }

        public void DisplayPost()
        {
            string line = new string('─', 60);
            Console.WriteLine($"\n{line}");
            Console.WriteLine($" POST #{PostId}");
            Console.WriteLine($"By: {Author} | Posted: {PostedAt.ToShortDateString()} at {PostedAt.ToShortTimeString()}");
            Console.WriteLine($"Content: {Content}");
            Console.WriteLine($"\nLikes ({likes.Count}):");
            if (likes.Count == 0)
                Console.WriteLine("  No likes yet");
            else
                foreach (Like like in likes) like.DisplayLike();

            Console.WriteLine($"\nComments ({comments.Count}):");
            if (comments.Count == 0)
                Console.WriteLine("  No comments yet");
            else
                foreach (Comment comment in comments) comment.DisplayComment();
            Console.WriteLine(line);
        }

        public int GetLikeCount() => likes.Count;
        public int GetCommentCount() => comments.Count;
    }
}

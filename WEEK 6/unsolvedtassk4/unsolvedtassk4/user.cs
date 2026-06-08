using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtassk4
{
    public class User
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public DateTime JoinedDate { get; set; }
        private List<Post> posts;
        private List<User> friends;

        public User(string username, string email)
        {
            Username = username;
            Email = email;
            JoinedDate = DateTime.Now;
            posts = new List<Post>();
            friends = new List<User>();
        }

        public Post CreatePost(string content)
        {
            Post newPost = new Post(Username, content);
            posts.Add(newPost);
            Console.WriteLine($"\n{Username} created a new post!");
            return newPost;
        }

        public void AddFriend(User friend)
        {
            if (!friends.Contains(friend))
            {
                friends.Add(friend);
                Console.WriteLine($"{Username} is now friends with {friend.Username}");
            }
            else
                Console.WriteLine($"{Username} is already friends with {friend.Username}");
        }

        public void DisplayProfile()
        {
            string line = new string('=', 50);
            Console.WriteLine($"\n{line}");
            Console.WriteLine($" USER PROFILE: {Username}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Joined: {JoinedDate.ToShortDateString()}");
            Console.WriteLine($"Friends: {friends.Count}");
            Console.WriteLine($"Posts: {posts.Count}");
            Console.WriteLine($"Total Likes Received: {GetTotalLikes()}");
            Console.WriteLine($"Total Comments Received: {GetTotalComments()}");
            Console.WriteLine(line);

            if (posts.Count > 0)
            {
                Console.WriteLine("\n RECENT POSTS:");
                foreach (Post post in posts) post.DisplayPost();
            }
        }

        private int GetTotalLikes()
        {
            int total = 0;
            foreach (Post post in posts) total += post.GetLikeCount();
            return total;
        }

        private int GetTotalComments()
        {
            int total = 0;
            foreach (Post post in posts) total += post.GetCommentCount();
            return total;
        }

        public List<Post> GetPosts() => posts;
    }


}

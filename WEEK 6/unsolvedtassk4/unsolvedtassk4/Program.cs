using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtassk4
{   
    
         class SocialMediaProgram
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SOCIAL MEDIA PLATFORM ===\n");

            // Create platform
            SocialMediaPlatform platform = new SocialMediaPlatform();

            // Create users
            User alice = new User("AliceWonder", "alice@example.com");
            User bob = new User("BobBuilder", "bob@example.com");
            User charlie = new User("CharlieChaplin", "charlie@example.com");

            // Add users
            platform.AddUser(alice);
            platform.AddUser(bob);
            platform.AddUser(charlie);

            // Add friends
            Console.WriteLine("\n--- Adding Friends ---");
            alice.AddFriend(bob);
            alice.AddFriend(charlie);
            bob.AddFriend(alice);
            charlie.AddFriend(alice);

            // Create posts
            Console.WriteLine("\n--- Creating Posts ---");
            Post post1 = alice.CreatePost("Having a great day at the beach! ");
            Post post2 = bob.CreatePost("Just finished coding a new app! ");
            Post post3 = alice.CreatePost("Coffee time!  Anyone want to join?");

            // Add comments
            Console.WriteLine("\n--- Adding Comments ---");
            post1.AddComment(bob.Username, "Looks amazing! Wish I was there!");
            post1.AddComment(charlie.Username, "So jealous! Enjoy!");
            post2.AddComment(alice.Username, "Great job Bob! What does it do?");
            post3.AddComment(bob.Username, "Count me in! ");

            // Add likes
            Console.WriteLine("\n--- Adding Likes ---");
            post1.AddLike(bob.Username);
            post1.AddLike(charlie.Username);
            post2.AddLike(alice.Username);
            post2.AddLike(charlie.Username);
            post3.AddLike(bob.Username);

            // Display profiles
            alice.DisplayProfile();
            bob.DisplayProfile();
            charlie.DisplayProfile();

            // Display all users
            platform.DisplayAllUsers();

            Console.WriteLine("\n📌 RELATIONSHIP TYPES IN THIS SYSTEM:");
            Console.WriteLine("• User → Posts: COMPOSITION (Posts deleted if user is deleted)");
            Console.WriteLine("• Post → Comments: COMPOSITION (Comments deleted if post is deleted)");
            Console.WriteLine("• Post → Likes: COMPOSITION (Likes deleted if post is deleted)");
            Console.WriteLine("• User → Friends: AGGREGATION (Friends exist independently)");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}


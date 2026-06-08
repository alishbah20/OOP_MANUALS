using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtassk2
{
    
        
       class MusicStreamingProgram
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== MUSIC STREAMING SERVICE ===\n");

            // Create songs
            Song song1 = new Song("Bohemian Rhapsody", "Queen", 355, "Rock");
            Song song2 = new Song("Shape of You", "Ed Sheeran", 233, "Pop");
            Song song3 = new Song("Blinding Lights", "The Weeknd", 200, "Pop");
            Song song4 = new Song("Stairway to Heaven", "Led Zeppelin", 482, "Rock");
            Song song5 = new Song("Rolling in the Deep", "Adele", 228, "Soul");

            // Create playlists
            Playlist rockPlaylist = new Playlist("Rock Classics", "Best rock songs of all time");
            Playlist popPlaylist = new Playlist("Pop Hits", "Top trending pop songs");

            // Add songs to playlists (Composition)
            rockPlaylist.AddSong(song1);
            rockPlaylist.AddSong(song4);

            popPlaylist.AddSong(song2);
            popPlaylist.AddSong(song3);
            popPlaylist.AddSong(song5);

            // Display playlists
            rockPlaylist.DisplayPlaylist();
            popPlaylist.DisplayPlaylist();

            // Test removal
            Console.WriteLine("\n--- Testing Removal ---");
            rockPlaylist.RemoveSong("Bohemian Rhapsody");
            rockPlaylist.DisplayPlaylist();

            Console.WriteLine("\nNote: Playlist and Song have COMPOSITION relationship");
            Console.WriteLine("(Songs are owned by the playlist and cannot exist independently)");
        }
    }
}

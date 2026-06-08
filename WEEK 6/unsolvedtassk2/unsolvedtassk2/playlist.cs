using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtassk2
{
    public class Playlist
    {
        public string Name { get; set; }
        public string Description { get; set; }
        private List<Song> songs; // Composition relationship

        public Playlist(string name, string description)
        {
            Name = name;
            Description = description;
            songs = new List<Song>(); // Playlist owns the songs
        }

        public void AddSong(Song song)
        {
            songs.Add(song);
            Console.WriteLine($"Added '{song.Title}' to playlist '{Name}'");
        }

        public void RemoveSong(string songTitle)
        {
            Song songToRemove = songs.Find(s => s.Title == songTitle);
            if (songToRemove != null)
            {
                songs.Remove(songToRemove);
                Console.WriteLine($"Removed '{songTitle}' from playlist '{Name}'");
            }
            else
            {
                Console.WriteLine($"Song '{songTitle}' not found in playlist");
            }
        }

        public void DisplayPlaylist()
        {
            Console.WriteLine($"\n=== Playlist: {Name} ===");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Total Songs: {songs.Count}");
            Console.WriteLine("-----------------------------------");

            if (songs.Count == 0)
            {
                Console.WriteLine("No songs in this playlist yet");
            }
            else
            {
                for (int i = 0; i < songs.Count; i++)
                {
                    Console.Write($"{i + 1}. ");
                    songs[i].DisplaySong();
                }
            }

            int totalDuration = 0;
            foreach (Song song in songs)
            {
                totalDuration += song.DurationSeconds;
            }
            int totalMinutes = totalDuration / 60;
            int totalSeconds = totalDuration % 60;
            Console.WriteLine($"\nTotal Duration: {totalMinutes}:{totalSeconds:D2}");
        }

        public int GetSongCount()
        {
            return songs.Count;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unsolvedtassk2
{
    public class Song
    {
        public string Title { get; set; }
        public string Artist { get; set; }
        public int DurationSeconds { get; set; }
        public string Genre { get; set; }

        public Song(string title, string artist, int durationSeconds, string genre)
        {
            Title = title;
            Artist = artist;
            DurationSeconds = durationSeconds;
            Genre = genre;
        }

        public void DisplaySong()
        {
            int minutes = DurationSeconds / 60;
            int seconds = DurationSeconds % 60;
            Console.WriteLine($"♪ {Title} - {Artist} ({minutes}:{seconds:D2}) [{Genre}]");
        }
    }
}

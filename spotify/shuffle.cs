using spotify;
using ADS;

namespace Shuffle {
    public class Song(string name, string author, string path) {
        public string Name = name;
        public string Author = author;
        string Path = path;

        override public string ToString()
        {
            return "Song(" + Name + " - " + Author + ")";
        }
    }
    public class EmptyShufflerException : Exception {
        public EmptyShufflerException() : base() {}
        public EmptyShufflerException(string message) : base(message) {}
        public EmptyShufflerException(string message, Exception parent) : base(message, parent) {}
    }
    public class Shuffler {
        private List<Song> Songs;
        private Random RandomGenerator;
        private PriorityHeap<Song> PriorityHeap;
        public Shuffler(Song[] songs) {
            Songs = [.. songs];
            PriorityHeap = new PriorityHeap<Song>(songs);
            RandomGenerator = new Random();
        }
        public Song NextSong() {
            if (PriorityHeap.Empty) throw new EmptyShufflerException();
            
            int choice = RandomGenerator.Next(1, PriorityHeap.Max);
            return PriorityHeap.Extract(choice);
        }

        public void AddSong(Song song) {
            Songs?.Add(song);
            PriorityHeap?.AddItem(song);
        }

        public List<Song> GetSongs() {
            return [.. Songs];
        }
    }
}
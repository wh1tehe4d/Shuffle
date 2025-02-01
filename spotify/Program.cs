using System.Diagnostics;
using ADS;
using Shuffle;
namespace spotify;



class Shuffle(Song[] Songs) {
    private readonly Song[] songs = Songs;
    private readonly Random random = new Random();
    private PriorityHeap<Song> Data = new PriorityHeap<Song>(Songs);
    public Song? NextSong() {
        if (Data.Empty) return null;
        int choice = random.Next(1, Data.Max);
        Console.WriteLine();
        Console.Write(Data);
        Console.WriteLine("Choice = {0} | Min = 1 | Max = {1}", choice, Data.Max);
        
        Song result = Data.Extract(choice);
        return result;
    }

    public void AddSong() {
    
    }

    override public string ToString() {
        string result = "[";
        foreach (Song song in songs) {
            result += song.ToString() + "; ";
        }

        return result.Substring(0, result.Length - 2) + "]";
    }
}



class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        Song les = new Song("Les", "Childish Gambino", "");
        Song vgj = new Song("vegan junkies", "Dušan Vlk", "");
        Song be = new Song("THE GREATEST", "Billie Eillish", "");
        Song fk = new Song("skylin", "Fvck Kvlt", "");
        Song dm = new Song("Enjoy the silence", "Depeche mode", "");
        Song[] songs = [les, vgj, be, fk, dm];
        Shuffle shuffler = new Shuffle(songs);
        Console.WriteLine(shuffler.NextSong());
        Console.WriteLine(shuffler.NextSong());
        Console.WriteLine(shuffler.NextSong());
        Console.WriteLine(shuffler.NextSong());

    }
}

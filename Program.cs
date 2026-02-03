using System;

namespace FunWithMusic
{
    class Program
    {
        enum MusicGenre
        {
            Rock,
            Pop,
            Jazz,
            Classical,
            HipHop
        }

        struct Music
        {
            public string Title;
            public string Artist;
            public string Album;
            public double Length; 
            public MusicGenre Genre;

            public Music(string title, string artist, string album, double length, MusicGenre genre)
            {
                Title = title;
                Artist = artist;
                Album = album;
                Length = length;
                Genre = genre;
            }

            public string Display()
            {
                return $"Title: {Title}\nArtist: {Artist}\nAlbum: {Album}\nLength: {Length} minutes\nGenre: {Genre}";
            }

            public void SetTitle(string newTitle)
            {
                Title = newTitle;
            }

            public void SetLength(double newLength)
            {
                Length = newLength;
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter the title of your favorite song:");
            string? tempTitle = Console.ReadLine();

            Console.WriteLine("Enter the artist:");
            string? tempArtist = Console.ReadLine();

            Console.WriteLine("Enter the album:");
            string? tempAlbum = Console.ReadLine();

            Console.WriteLine("Enter the length of the song in minutes (e.g., 3.5):");
            double tempLength = double.Parse(Console.ReadLine()!);

            Console.WriteLine("Select a genre:");
            Console.WriteLine("R - Rock\nP - Pop\nJ - Jazz\nC - Classical\nH - HipHop");

            MusicGenre tempGenre;
            char g = char.Parse(Console.ReadLine()!.ToUpper());

            switch (g)
            {
                case 'R':
                    tempGenre = MusicGenre.Pop;
                    break;
                case 'P':
                    tempGenre = MusicGenre.Pop;
                    break;
                case 'J':
                    tempGenre = MusicGenre.Jazz;
                    break;
                case 'C':
                    tempGenre = MusicGenre.Classical;
                    break;
                case 'H':
                    tempGenre = MusicGenre.HipHop;
                    break;
                default:
                    tempGenre = MusicGenre.Rock;
                    break;
            }

            Music song = new Music(tempTitle!, tempArtist!, tempAlbum!, tempLength, tempGenre);

            Console.WriteLine("First song info:");
            Console.WriteLine(song.Display());

            Music moreMusic = song;

            Console.WriteLine("\nEnter the title of the second song from the same album:");
            string? newTitle = Console.ReadLine();

            Console.WriteLine("Enter the length of the second song in minutes:");
            double newLength = double.Parse(Console.ReadLine()!);

            moreMusic.SetTitle(newTitle!);
            moreMusic.SetLength(newLength);

            Console.WriteLine("First song again:");
            Console.WriteLine(song.Display());

            Console.WriteLine("\nSecond song info:");
            Console.WriteLine(moreMusic.Display());
        }
    }
}


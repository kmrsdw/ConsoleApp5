using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace SerializationTasks
{
    class Program
    {
        static void Main(string[] args)
        {
            
            // Завдання 1
            

            Console.WriteLine("Введіть числа через пробіл:");

            int[] numbers = Console.ReadLine()
                .Split(' ')
                .Select(int.Parse)
                .ToArray();

            Console.WriteLine("\n1 - Видалити прості числа");
            Console.WriteLine("2 - Видалити числа Фібоначчі");

            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                numbers = numbers
                    .Where(n => !IsPrime(n))
                    .ToArray();
            }
            else if (choice == 2)
            {
                numbers = numbers
                    .Where(n => !IsFibonacci(n))
                    .ToArray();
            }

            Console.WriteLine("\nРезультат:");

            foreach (int number in numbers)
                Console.Write(number + " ");

             
            string jsonNumbers = JsonSerializer.Serialize(numbers);

            
            File.WriteAllText("numbers.json", jsonNumbers);

            Console.WriteLine("\n\nМасив збережено у файл.");

            
            string loadedJson = File.ReadAllText("numbers.json");

            int[] loadedNumbers =
                JsonSerializer.Deserialize<int[]>(loadedJson);

            Console.WriteLine("\nДесеріалізований масив:");

            foreach (int number in loadedNumbers)
                Console.Write(number + " ");

           
            // Завдання 2-4
           

            List<Album> albums = new List<Album>();

            Album album1 = new Album
            {
                AlbumName = "Hybrid Theory",
                Artist = "Linkin Park",
                Year = 2000,
                Duration = 37,
                Studio = "Warner Bros",
                Songs = new List<Song>
                {
                    new Song
                    {
                        Name = "In The End",
                        Duration = 4,
                        Style = "Rock"
                    },

                    new Song
                    {
                        Name = "Crawling",
                        Duration = 3,
                        Style = "Rock"
                    }
                }
            };

            Album album2 = new Album
            {
                AlbumName = "Thriller",
                Artist = "Michael Jackson",
                Year = 1982,
                Duration = 42,
                Studio = "Epic Records",
                Songs = new List<Song>
                {
                    new Song
                    {
                        Name = "Thriller",
                        Duration = 6,
                        Style = "Pop"
                    },

                    new Song
                    {
                        Name = "Beat It",
                        Duration = 4,
                        Style = "Pop"
                    }
                }
            };

            albums.Add(album1);
            albums.Add(album2);

            Console.WriteLine("\n\nІнформація про альбоми:\n");

            foreach (Album album in albums)
            {
                Console.WriteLine($"Альбом: {album.AlbumName}");
                Console.WriteLine($"Виконавець: {album.Artist}");
                Console.WriteLine($"Рік: {album.Year}");
                Console.WriteLine($"Тривалість: {album.Duration}");
                Console.WriteLine($"Студія: {album.Studio}");

                Console.WriteLine("Пісні:");

                foreach (Song song in album.Songs)
                {
                    Console.WriteLine(
                        $" - {song.Name}, {song.Duration} хв, {song.Style}");
                }

                Console.WriteLine();
            }

            
            string jsonAlbums =
                JsonSerializer.Serialize(albums,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

           
            File.WriteAllText("albums.json", jsonAlbums);

            Console.WriteLine("Альбоми збережені у файл.");

           
            string loadedAlbumsJson =
                File.ReadAllText("albums.json");

            List<Album> loadedAlbums =
                JsonSerializer.Deserialize<List<Album>>(loadedAlbumsJson);

            Console.WriteLine("\nДесеріалізовані альбоми:\n");

            foreach (Album album in loadedAlbums)
            {
                Console.WriteLine($"Альбом: {album.AlbumName}");
                Console.WriteLine($"Виконавець: {album.Artist}");

                foreach (Song song in album.Songs)
                {
                    Console.WriteLine($"Пісня: {song.Name}");
                }

                Console.WriteLine();
            }
        }

        static bool IsPrime(int number)
        {
            if (number < 2)
                return false;

            for (int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0)
                    return false;
            }

            return true;
        }

       
        static bool IsFibonacci(int number)
        {
            int a = 0;
            int b = 1;

            while (b < number)
            {
                int temp = a + b;
                a = b;
                b = temp;
            }

            return b == number || number == 0;
        }
    }

    class Album
    {
        public string AlbumName { get; set; }

        public string Artist { get; set; }

        public int Year { get; set; }

        public int Duration { get; set; }

        public string Studio { get; set; }

        public List<Song> Songs { get; set; }
    }

    class Song
    {
        public string Name { get; set; }

        public int Duration { get; set; }

        public string Style { get; set; }
    }
}
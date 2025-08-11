using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABORATORY_ACTIVITY16
{
    internal class Program
    {
        class Movie
        {
            public string Title { get; set; }
            public string Rating { get; set; }
            public int Duration { get; set; }
            public List<string> Tags { get; set; }
            public double Score { get; set; }

            public Movie(string title, string rating, int duration, List<string> tags, double score)
            {
                Title = title;
                Rating = rating;
                Duration = duration;
                Tags = tags;
                Score = score;
            }
        }

        static readonly List<string> ValidRatings = new List<string> { "G", "PG", "PG-13", "R" };

        static void Main(string[] args)
        {
            Console.WriteLine("Movie Night Recommender \n");

            List<Movie> catalog = new List<Movie>
            {
                new Movie("The Incredibles", "PG", 115, new List<string>{ "Action", "Comedy", "Family" }, 8.0),
                new Movie("Finding Nemo", "G", 100, new List<string>{ "Adventure", "Family" }, 8.1),
                new Movie("Avengers: Endgame", "PG-13", 181, new List<string>{ "Action", "Sci-Fi" }, 8.4),
                new Movie("The Notebook", "PG-13", 123, new List<string>{ "Romance", "Drama" }, 7.8),
                new Movie("Joker", "R", 122, new List<string>{ "Drama", "Thriller" }, 8.5)
            };


            Console.Write("Enter allowed ratings (comma separated, e.g., G,PG,PG-13): ");
            List<string> allowedRatings = Console.ReadLine()
                                                 .Split(',')
                                                 .Select(r => r.Trim().ToUpper())
                                                 .Where(r => ValidRatings.Contains(r))
                                                 .ToList();

            if (allowedRatings.Count == 0)
            {
                Console.WriteLine("No valid ratings provided. Exiting.");
                return;
            }

            Console.Write("Enter max duration (minutes): ");
            int maxDuration = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter mood tag (e.g., Action, Comedy, Romance): ");
            string mood = Console.ReadLine().Trim();

            var filtered = catalog
                .Where(m => allowedRatings.Contains(m.Rating))
                .Where(m => m.Duration <= maxDuration)
                .Where(m => m.Tags.Any(t => t.Equals(mood, StringComparison.OrdinalIgnoreCase)))
                .OrderByDescending(m => m.Score)
                .ToList();

            Console.WriteLine("\n Recommended Movies ");
            if (filtered.Count == 0)
            {
                Console.WriteLine("No movies match your preferences.");
            }
            else
            {
                foreach (var movie in filtered)
                {
                    Console.WriteLine($"{movie.Title} ({movie.Rating}, {movie.Duration} min) - Score: {movie.Score}");
                }
            }
        }
    }
}
        
using System.Collections.Generic;
using MovieApi.Repository;
using MovieApi.Models;

namespace MovieApi.Repository
{
    public class MovieRepository : IMovieRepository
    {
        private static readonly List<Movie> movies = new List<Movie>(10)
        {
            new Movie {Name="Fight Club", Genre="Action", Year=1999},
            new Movie {Name="Bladerunner 2049", Genre="Sci-Fi", Year=2017},
            new Movie {Name="Brothers", Genre="Thriller", Year=2009},
        };

        public MovieRepository()
        {
            
        }

        public IEnumerable<Movie> GetAll()
        {
            return movies;
        }

        public Movie GetMovieByName(string name)
        {
            foreach(Movie m in movies)
            {
                if(m.Name.Equals(name))
                    return m;
            };
            return null;
        }

        public void InsertMovie(Movie movieIn)
        {
            movies.Add(movieIn);
        }

        public void UpdateMovie(string name, Movie movieIn)
        {
            foreach(Movie m in movies)
            {
                if (m.Name.Equals(name))
                {
                    m.Name=movieIn.Name;
                    m.Genre=movieIn.Genre;
                    m.Year=movieIn.Year;
                }
            }
        }

        public void DeleteMovie(string name)
        {
            foreach(Movie m in movies)
            {
                if(m.Name.Equals(name))
                {
                    movies.Remove(m);
                    return;
                }
            }
        }
    }
}
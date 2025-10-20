using Microsoft.Extensions.Configuration;
using Design.Models;
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Design.Api
{
    public class MovieApi
    {
        private static string GetApiKey()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");
            var config = builder.Build();
            return config["MovieApi:ApiKey"];
        }

        private static async Task<T> SendRequest<T>(string url)
        {
            using var http = new HttpClient();
            var apiKey = GetApiKey();
            var response = await http.GetAsync($"{url}&api_key={apiKey}");
            if (!response.IsSuccessStatusCode)
                throw new Exception("Ошибка запроса к API");

            return await response.Content.ReadFromJsonAsync<T>();
        }

        /// <summary>
        /// Получение популярных фильмов
        /// </summary>
        public static async Task<Movies> GetPopularMovies(int page = 1)
        {
            return await SendRequest<Movies>(
                $"https://api.themoviedb.org/3/movie/popular?language=ru-RU&page={page}&include_adult=true"
            );
        }

        /// <summary>
        /// Поиск фильмов по имени
        /// </summary>
        public static async Task<Movies> SearchMovies(string name, int page = 1)
        {
            return await SendRequest<Movies>(
                $"https://api.themoviedb.org/3/search/movie?language=ru-RU&query={name}&page={page}&include_adult=false"
            );
        }

        /// <summary>
        /// Получение фильма по Id
        /// </summary>
        public static async Task<Movie> GetMovieById(int id)
        {
            return await SendRequest<Movie>(
                $"https://api.themoviedb.org/3/movie/{id}?language=ru-RU"
            );
        }
    }
}

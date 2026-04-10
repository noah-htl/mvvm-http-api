using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows;
using mvvm_api_client.Models;

namespace mvvm_api_client.Services
{
    public class JokeService
    {
        private static HttpClient httpClient = new HttpClient();

        public JokeService()
        {
            httpClient.DefaultRequestHeaders.Host = "v2.jokeapi.dev";
            httpClient.DefaultRequestHeaders.Add("User-Agent", "Jobsuche/2.9.2 (de.arbeitsagentur.jobboerse; build:1077; iOS 15.1.0) Alamofire/5.4.4");
            httpClient.BaseAddress = new Uri("https://v2.jokeapi.dev/joke/");
        }

        public async Task<Joke> searchJokes(string category)
        {

            HttpResponseMessage message = await httpClient.GetAsync(category);
            var x = message.RequestMessage.Headers;
            //MessageBox.Show(await message.Content.ReadAsStringAsync());
            message.EnsureSuccessStatusCode();
            Joke joke = await message.Content.ReadFromJsonAsync<Joke>();
            return joke;
        }
    }
}

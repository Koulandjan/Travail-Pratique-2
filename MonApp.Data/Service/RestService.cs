using MonApp.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace MonApp.Data.Services
{
    public class RestService
    {
       
            private readonly HttpClient _client = new HttpClient();

            public async Task<List<User>> GetUsersFromApiAsync()
            {
                try
                {
                    // On appelle l'URL et on désérialise directement en UserResponse
                    var response = await _client.GetFromJsonAsync<UserResponse>("https://dummyjson.com/users");

                    return response?.Users ?? new List<User>();
                }
                catch (Exception ex)
                {
                    // En cas d'erreur on retourne une liste vide
                    return new List<User>();
                }
            }
        }

        // Classe de support pour lire le format spécifique de l'API
        public class UserResponse
        {
            [JsonPropertyName("users")]
            public List<User> Users { get; set; }
        }
    }


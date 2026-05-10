using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace MonApp.Model.Entities
{
    public class User
    {
        public int Id { get; set; }

        [JsonPropertyName("firstName")] // Lie "firstName" du JSON à "Nom"
        public string Nom { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("password")]
        public string MotDePasse { get; set; }

        public User() { }

        public User(string nom, string email, string motDePasse)
        {
            Nom = nom;
            Email = email;
            MotDePasse = motDePasse;
        }
    }
}

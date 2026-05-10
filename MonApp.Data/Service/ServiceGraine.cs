using MonApp.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Globalization;

namespace MonApp.Data.Service
{
     public class ServiceGraine
    {
        public List<Graine> Charger(string chemin)
        {
            var lignes = File.ReadAllLines(chemin);
            var liste = new List<Graine>();

            for (int i = 1; i < lignes.Length; i++)
            {
                var c = lignes[i].Split(';');
                if (c.Length < 8) continue; 

                // CultureInfo.InvariantCulture pour lire les points '.'
                var graine = new Graine(
                    c[0], // Variété
                    double.Parse(c[1], CultureInfo.InvariantCulture), 
                    double.Parse(c[2], CultureInfo.InvariantCulture), 
                    double.Parse(c[3], CultureInfo.InvariantCulture), 
                    double.Parse(c[4], CultureInfo.InvariantCulture), 
                    double.Parse(c[5], CultureInfo.InvariantCulture), 
                    double.Parse(c[6], CultureInfo.InvariantCulture), 
                    double.Parse(c[7], CultureInfo.InvariantCulture)  
                );

                liste.Add(graine);
            }
            return liste;
        }
    }
}

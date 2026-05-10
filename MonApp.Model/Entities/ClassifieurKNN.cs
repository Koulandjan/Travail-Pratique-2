using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonApp.Model.Entities
{
    public class ClassifieurKNN
    {
        // Identifiant unique (utilisé par Entity Framework)
        public int Id { get; set; }

     
        public int K{ get; set; }
        
        [NotMapped]
       public Distance Distance{ get; set; }
        public List<Graine> Dataset { get; set; } = new List<Graine>();

        public ClassifieurKNN() { } // Constructeur vide requis par Entity Framework

        public ClassifieurKNN(int k, Distance distance, List<Graine> dataset)
        {
            K = k;
            Distance = distance;
            Dataset = dataset;
        }

        public string Classifier(Graine test)
        {
            var distances = new List<(double dist, string classe)>();

            foreach (var g in Dataset)
            {
                double d = Distance.CalculerDistance(g, test);
                distances.Add((d, g.Variety));
            }

            Trier(distances);

            var votes = new Dictionary<string, int>();
            for (int i = 0; i < K && i < distances.Count; i++)
            {
                string classe = distances[i].classe;
                if (!votes.ContainsKey(classe))
                    votes[classe] = 0;
                votes[classe]++;
            }

            string gagnant = "";
            int max = 0;
            foreach (var v in votes)
            {
                if (v.Value > max)
                {
                    max = v.Value;
                    gagnant = v.Key;
                }
            }

            return gagnant;
        }

        public static void Trier(List<(double dist, string classe)> liste)
        {
            for (int i = 0; i < liste.Count - 1; i++)
                for (int j = 0; j < liste.Count - i - 1; j++)
                    if (liste[j].dist > liste[j + 1].dist)
                    {
                        var temp = liste[j];
                        liste[j] = liste[j + 1];
                        liste[j + 1] = temp;
                    }
        }

    }
}

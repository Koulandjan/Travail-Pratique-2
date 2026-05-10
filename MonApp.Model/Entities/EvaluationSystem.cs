using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonApp.Model.Entities
{
    internal class EvaluationSystem
    {
        public int nbKamaCorrect, nbKamaRosa, nbKamaCanadian;
        public int nbRosaKama, nbRosaCorrect, nbRosaCanadian;
        public int nbCanadianKama, nbCanadianRosa, nbCanadianCorrect;

        public void ConstruireMatrice(ClassifieurKNN knn, List<Graine> testSet)
        {
            foreach (var g in testSet)
            {
                string prediction = knn.Classifier(g);
                string reel = g.Variety;

                if (reel == "Kama")
                {
                    if (prediction == "Kama") nbKamaCorrect++;
                    else if (prediction == "Rosa") nbKamaRosa++;
                    else nbKamaCanadian++;
                }
                else if (reel == "Rosa")
                {
                    if (prediction == "Kama") nbRosaKama++;
                    else if (prediction == "Rosa") nbRosaCorrect++;
                    else nbRosaCanadian++;
                }
                else
                {
                    if (prediction == "Kama") nbCanadianKama++;
                    else if (prediction == "Rosa") nbCanadianRosa++;
                    else nbCanadianCorrect++;
                }
            }
        }

        public double CalculerExactitude()
        {
            int correct = nbKamaCorrect + nbRosaCorrect + nbCanadianCorrect;
            int total = nbKamaCorrect + nbKamaRosa + nbKamaCanadian
                      + nbRosaKama + nbRosaCorrect + nbRosaCanadian
                      + nbCanadianKama + nbCanadianRosa + nbCanadianCorrect;

            return total == 0 ? 0 : (double)correct / total * 100;
        }

        public int[][] Matrice()
        {
            return new int[][]
            {
                new int[] { nbKamaCorrect,   nbKamaRosa,     nbKamaCanadian   },
                new int[] { nbRosaKama,      nbRosaCorrect,  nbRosaCanadian   },
                new int[] { nbCanadianKama,  nbCanadianRosa, nbCanadianCorrect}
            };
        }
    }
}


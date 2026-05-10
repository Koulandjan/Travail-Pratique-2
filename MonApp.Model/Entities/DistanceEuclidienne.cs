using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonApp.Model.Entities
{
    public class DistanceEuclidienne:Distance
    {
        public override double CalculerDistance(Graine a, Graine b)// cette methode permet de calculer la distance
        {
            double[] tab1 = { b.Area, b.Perimeter, b.Compactness, b.Kernel_Length, b.Kernel_Width, b.Asymmetry_Coefficient, b.Groove_Length };
            double[] tab2 = { a.Area, a.Perimeter, a.Compactness, a.Kernel_Length, a.Kernel_Width, a.Asymmetry_Coefficient, a.Groove_Length };

            double som = 0;

            for (int i = 0; i < tab1.Length; i++)
            {
                double diff = tab1[i] - tab2[i];
                som += diff * diff;
            }
            
            return Math.Sqrt(som);
        }
    }
}

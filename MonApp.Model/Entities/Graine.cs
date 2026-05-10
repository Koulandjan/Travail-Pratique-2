using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonApp.Model.Entities
{
    public class Graine
    {
        public int Id { get; set; }
        public string Variety { get; set; }
        public double Area { get; set; }
        public double Perimeter { get; set; }
        public double Compactness { get; set; }
        public double Kernel_Length { get; set; }
        public double Kernel_Width { get; set; }
        public double Asymmetry_Coefficient { get; set; }
        public double Groove_Length { get; set; }

        public Graine() { } // EF pour la persistance des donnees
        public Graine(string variety, double area, double perimeter, double compactness, 
            double kernel_Lengt, double kernel_width, double asymmetry_coefficient,
            double groove_length)
        {
            this.Variety = variety;
            this.Area = area;
            this.Perimeter = perimeter;
            this.Compactness = compactness;
            this.Kernel_Length = kernel_Lengt;
            this.Kernel_Width = kernel_width;
            this.Asymmetry_Coefficient = asymmetry_coefficient;
            this.Groove_Length = groove_length;

        }
       

    }

      
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonApp.Model.Entities
{
     public class PredictionResultat
    {
        public int Index { get; set; }
        public string RealClass { get; set; }
        public string PredClass { get; set; }
        public string IsCorrect => RealClass == PredClass ? "✓" : "✗";
    }
}

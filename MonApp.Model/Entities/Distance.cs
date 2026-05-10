using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonApp.Model.Entities
{
    public abstract class Distance
    {
        public abstract double CalculerDistance(Graine a, Graine b);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonApp.Model.Entities
{
    public class Experience
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int K { get; set; }
        public string Distance { get; set; }
        public string Accuracy { get; set; }
        public string AuthorName { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX1A_AEKROE
{
    internal class Star
    {
        public string Name { get; set; }
        public int Distance { get; set; }
        public decimal Magnitude { get; set; }
        public string Type { get; set; }
        public string Constellation { get; set; }
        public Star(string name, int distance, decimal magnitude, string type, string constellation)
        {
            Name = name;
            Distance = distance;
            Magnitude = magnitude;
            Type = type;
            Constellation = constellation;
        }
        public Star() { }
    }
}

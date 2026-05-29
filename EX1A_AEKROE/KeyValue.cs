using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EX1A_AEKROE
{
    internal class KeyValue
    {
        public KeyValue() { }
        public KeyValue(string key, string value) 
        { 
            this.Key = key;
            this.Value = value;
        }

        public string Key { get; set; }
        public string Value { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    [Serializable]
    public class Bilan
    {
        public string Name { get; set; }
        public double? CalculatedValue { get; set; }

        public Bilan()
        {

        }
        public Bilan(string Name, double? CalculatedValue)
        {
            this.Name = Name;
            this.CalculatedValue = CalculatedValue;
        }
    }
}

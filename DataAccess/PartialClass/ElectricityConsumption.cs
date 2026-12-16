using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    [Serializable]
    public partial class ElectricityConsumption
    {
        private string _compoundName;
        public string CompoundName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_compoundName)) return _compoundName;
                else return Name + " | " + ArabicName;
            }
            set { _compoundName = value; }
        }
    }
}

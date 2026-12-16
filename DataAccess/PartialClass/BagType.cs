using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    [Serializable]
    public partial  class BagType
    {
        private string _compoundName;
        public string CompoundName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_compoundName)) return _compoundName;
                return Name + " | " + ArabicName;
            }
            set => _compoundName = value;
        }
        private int _uiid;
        public int Uiid 
        {
            get
            {
                if (_uiid != 0) return _uiid;
                return Id;
            }
            set => _uiid = value;
        }
        public bool IsFromUi { get; set; }
    }
}

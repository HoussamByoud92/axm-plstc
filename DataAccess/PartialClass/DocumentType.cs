using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    [Serializable]
    public partial class DocumentType
    {
        public string CompoundName => Name + " | " + ArabicName;
    }
}

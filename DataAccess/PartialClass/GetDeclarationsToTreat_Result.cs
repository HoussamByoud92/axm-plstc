using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public partial class GetDeclarationsToTreat_Result
    {
        
        public DateTime? DecisionMakingDate { get; set; }

        public bool? Timeout { get; set; }

        public string DeducedStatus { get; set; }

        public DateTime? MaxDateForSendingCI { get; set; }

        public bool? SendingCITimeout { get; set; }

        public int StoresNumber { get; set; }

        public int FactoriesNumber { get; set; }

    }
}

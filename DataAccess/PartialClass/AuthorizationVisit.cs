using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    [Serializable]
    public partial class AuthorizationVisit
    {
        public string UiStatus { get; set; }
        public int StatusId { get; set; }
        public string EngineStatus { get; set; }
    }
}

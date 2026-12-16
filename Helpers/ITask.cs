using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helpers
{
    public interface ITask
    {
        Guid InstanceId { get; set; }
        string Status { get; set; }
        string EngineStatus { get; set; }
        int StatusId { get; set; }
        string UserName { get; set; }
    }
}

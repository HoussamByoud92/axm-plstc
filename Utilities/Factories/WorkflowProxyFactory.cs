using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Factories
{
    public static class WorkflowProxyFactory
    {
        public static IWokflowContract CreateProxy()
        {
            return new WorkflowProxy();
        }
    }
}

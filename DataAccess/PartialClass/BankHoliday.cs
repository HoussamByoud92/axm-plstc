using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    [Serializable]
    public partial class BankHoliday
    {
        public BankHoliday()
        {

        }

        public BankHoliday(int codeYear, string label, DateTime date)
        {
            CodeYear = codeYear;
            Label = label;
            Date = date;
        }
    }
}

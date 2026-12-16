using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess
{
    public class MonthlyDeclarationsModel
    {
        public int Id { get; set; }
        public string FirstColumn { get; set; }
        public Double? JanuaryValue { get; set; }
        public Double? FebruaryValue { get; set; }
        public Double? MarchValue { get; set; }
        public Double? AprilValue { get; set; }
        public Double? MayValue { get; set; }
        public Double? JuneValue { get; set; }
        public Double? JulyValue { get; set; }
        public Double? AugustValue { get; set; }
        public Double? SeptemberValue { get; set; }
        public Double? OctoberValue { get; set; }
        public Double? NovemberValue { get; set; }
        public Double? DecemberValue { get; set; }

    }
}

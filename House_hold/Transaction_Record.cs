using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace House_hold
{
    internal class Transaction_Record
    {
        public DateTime date { get; set; }

        public string type { get; set; }
        public decimal amount { get; set; }
        public string note { get; set; }

        public decimal balance { get; set; }
    }
}

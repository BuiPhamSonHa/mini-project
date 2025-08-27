using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCallCenter.Dto
{
    public class AccountDto
    {
        public string Extend { get; set; }      // Corresponds to the "extend" property
        public string Password { get; set; }    // Corresponds to the "password" property
        public string Source { get; set; }      // Corresponds to the "source" property
        public string Domain { get; set; }
    }
}

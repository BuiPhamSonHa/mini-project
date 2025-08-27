using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCallCenter.Dto
{
    public class ContactDto
    {
        public string Destination { get; set; }
        public string DestinationType { get; set; }
        public bool IsContact { get; set; }
        public List<ContactHistoryDto> Histories { get; set; }

        public DateTime LastActiveDateTime { get; set; }


    }

    public class ContactHistoryDto
    {
        public string Destination { get; set; }
        public string From { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public string Status { get; set; }
        public string Reason { get; set; }
        public string CallType { get; set; }
    }
}

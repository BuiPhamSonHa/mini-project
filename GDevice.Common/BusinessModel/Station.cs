using GDevice.Common.UIModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDevice.Common.BusinessModel
{
    [Serializable]
    public class Station
    {
        public string id { get; set; }
        public string name { get; set; }
        public string province_id { get; set; }
        public ProvinceModel Province { get; set; }
    }
}

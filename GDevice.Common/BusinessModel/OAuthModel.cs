using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace GDevice.Common.BusinessModel
{
    [Serializable]
    public class OAuthModel
    {
        public string token_type { get; set; }
        public string scope { get; set; }
        public string expires_in { get; set; }
        public string access_token { get; set; }
        public string refresh_token { get; set; }
        public string id_token { get; set; }
        public string factor_id { get; set; }
        public string account_id { get; set; }
        public long session_expire_at { get; set; }
        public OAuthStateModel state { get; set; }
        public List<AccountFactorsModel> account_factors { get; set; }
    }
    [Serializable]
    public class OAuthStateModel
    {
        public string token { get; set; }
        public string name { get; set; }
        public long expires_at { get; set; }
    }
    [Serializable]
    public class AccountFactorsModel
    {
        public string id { get; set; }
        public string account_id { get; set; }
        public string type { get; set; }
        public string name { get; set; }
    }

    public class UserAuthVersion
    {
        [JsonProperty("version")]
        public int Version { get; set; }
    }
}

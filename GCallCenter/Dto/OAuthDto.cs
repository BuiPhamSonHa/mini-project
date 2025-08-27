using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GCallCenter.Dto
{
    public class OAuthDto
    {
        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        [JsonProperty("scope")]
        public string Scope { get; set; }

        [JsonProperty("expires_in")]
        public string ExpiresIn { get; set; }

        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }

        [JsonProperty("id_token")]
        public string IdToken { get; set; }

        [JsonProperty("factor_id")]
        public string FactorId { get; set; }

        [JsonProperty("account_id")]
        public string AccountId { get; set; }

        [JsonProperty("session_expire_at")]
        public long SessionExpireAt { get; set; }

        [JsonProperty("state")]
        public OAuthStateDto State { get; set; }

        [JsonProperty("account_factors")]
        public List<AccountFactorsDto> AccountFactors { get; set; }
    }

    [Serializable]
    public class OAuthStateDto
    {
        [JsonProperty("token")]
        public string Token { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("expires_at")]
        public long ExpiresAt { get; set; }
    }

    [Serializable]
    public class AccountFactorsDto
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("account_id")]
        public string AccountId { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }

    public class UserAuthVersion
    {
        [JsonProperty("version")]
        public int Version { get; set; }
    }
}

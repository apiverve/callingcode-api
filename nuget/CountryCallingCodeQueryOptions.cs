using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.CountryCallingCode
{
    /// <summary>
    /// Query options for the Country Calling Code API
    /// </summary>
    public class CountryCallingCodeQueryOptions
    {
        /// <summary>
        /// The country: a 2 or 3 letter ISO code (e.g. FR or FRA; UK is read as GB), an IOC code (e.g. GER) or an English name (e.g. France)
        /// </summary>
        [JsonProperty("country")]
        public string Country { get; set; }

        /// <summary>
        /// Include the dialing block: the international prefix, and (paid plans) the national prefix, regions sharing the calling code, valid number lengths and example numbers
        /// </summary>
        [JsonProperty("dialing")]
        public bool? Dialing { get; set; }
    }
}

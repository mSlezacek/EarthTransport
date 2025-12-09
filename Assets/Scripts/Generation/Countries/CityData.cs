using Newtonsoft.Json;
using System;
using System.Collections;
using UnityEngine;

namespace Data
{
    [Serializable]
    public class Cities
    {
        [JsonProperty("features")]
        public City[] cities;
        public Cities(City[] cities) { this.cities = cities; }
    }

    [Serializable]
    public class City
    {
        public string name;
        public bool capital;
        public int population;
        public string country;
        public string sov_country;

        public float latitude;
        public float longitude;
    }
}
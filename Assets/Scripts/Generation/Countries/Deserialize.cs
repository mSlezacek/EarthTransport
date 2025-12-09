using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CountriesData;
using Newtonsoft.Json;
using System.IO;


namespace Data
{
    public static class Deserialize
    {
        public static Countries DeserializeCountries(TextAsset jsonData)
        {
            JsonConvert.DefaultSettings = () => new JsonSerializerSettings
            {
                Converters = new List<JsonConverter> { new CountriesData.Json.GeometryConverter(),
                                                   new CountriesData.Json.RoundingConverter(),
                                                   new CountriesData.Json.CountryConverter(),
                                                   new CountriesData.Json.CountriesConverter() }
            };
            Countries countries = JsonConvert.DeserializeObject<Countries>(jsonData.text);
            Debug.Log("Countries deserialized");
            return countries;
        }

        public static List<Map> DeserializeMap(string path)
        {
            string jsonData = File.ReadAllText(path);
            List<Map> map = JsonConvert.DeserializeObject<List<Map>>(jsonData);
            Debug.Log("Map deserialized");
            return map;
        }

        public static Cities DeserializeCities(TextAsset jsonData)
        {
            JsonConvert.DefaultSettings = () => new JsonSerializerSettings
            {
                Converters = new List<JsonConverter> {new CountriesData.Json.CityConverter(),
                                                   new CountriesData.Json.CitiesConverter() }
            };
            Cities cities = JsonConvert.DeserializeObject<Cities>(jsonData.text);
            Debug.Log("Cities deserialized");
            return cities;
        }
    }
}

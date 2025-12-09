using CountriesData.Json;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Data
{
    public class Countries
    {
        [JsonProperty("features")]
        public Country[] countries;

        public Countries(Country[] countries) { this.countries = countries; }
    }
    public class Country
    {
        public Properties properties;
        public Geometry geometry;
        public City capital;
        public List<City> cities;
        public Country(Properties properties, Geometry geometry)
        {
            this.properties = properties;
            this.geometry = geometry;
            cities = new List<City>();
        }
    }
    public class Properties
    {
        [JsonProperty("NAME")]
        public string name;
        [JsonProperty("ISO_A3")]
        public string code;
        [JsonProperty("POP_EST"), JsonConverter(typeof(RoundingConverter))]
        public int population;
        [JsonProperty("GDP_MD")]
        public double GDP;
    }
    public class Geometry
    {
        public Polygon[] polygons;
        public Geometry(Polygon[] polygons) { this.polygons = polygons; }
        public Geometry() { }
    }
    public class Polygon
    {
        public Path[] paths;
        public Polygon(Path[] paths) { this.paths = paths; }
    }
    public class Path
    {
        public Coordinate[] coords;
        public Path(Coordinate[] coords) { this.coords = coords; }
    }
    public class Coordinate
    {
        public float latitude;
        public float longitude;

        public Coordinate(float latitude, float longitude)
        {
            this.latitude = latitude;
            this.longitude = longitude;
        }
    }

}
using System;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Data;

namespace CountriesData.Json
{
    public class RoundingConverter : JsonConverter<int>
    {
        public RoundingConverter() { }
        public override void WriteJson(JsonWriter writer, int value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override int ReadJson(JsonReader reader, Type objectType, int existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            return Convert.ToInt32(reader.Value);
        }
        public override bool CanWrite
        {
            get { return false; }
        }
    }

    public class CountriesConverter : JsonConverter<Countries>
    {
        public CountriesConverter() { }

        public override void WriteJson(JsonWriter writer, Countries value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override Countries ReadJson(JsonReader reader, Type objectType, Countries existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            List<Country> countries = new List<Country>();

            while((string)reader.Value != "features") { reader.Read(); }
            reader.Read();
            while(reader.TokenType != JsonToken.EndArray)
            {
                Country country = serializer.Deserialize<Country>(reader);
                countries.Add(country);
            }
            while(reader.Read());
            return new Countries(countries.ToArray());
        }
        public override bool CanWrite
        {
            get { return false; }
        }
    }

    public class CountryConverter : JsonConverter<Country>
    {
        public CountryConverter() { }

        public override void WriteJson(JsonWriter writer, Country value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override Country ReadJson(JsonReader reader, Type objectType, Country existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            while((string)reader.Value != "properties") { reader.Read(); }
            reader.Read();
            Properties properties = serializer.Deserialize<Properties>(reader);
            reader.Read();
            reader.Skip();
            Geometry geometry = serializer.Deserialize<Geometry>(reader);
            return new Country(properties, geometry);
        }

        public override bool CanWrite
        {
            get { return false; }
        }
    }

    public class GeometryConverter : JsonConverter<Geometry>
    {
        public GeometryConverter() { }
        public override void WriteJson(JsonWriter writer, Geometry value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override Geometry ReadJson(JsonReader reader, Type objectType, Geometry existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            List<Coordinate> coordinates = new List<Coordinate>();
            List<Path> paths = new List<Path>();
            List<Polygon> polygons = new List<Polygon>();

            int startDepth = reader.Depth;

            while(reader.Read() && reader.TokenType != JsonToken.StartArray) { }
            while (reader.Read() && reader.Depth > startDepth)
            {
                if (reader.TokenType == JsonToken.Float || reader.TokenType == JsonToken.Integer)
                {
                    double x = Convert.ToDouble(reader.Value);
                    reader.Read();
                    double y = Convert.ToDouble(reader.Value);
                    Coordinate coord = new Coordinate((float)x, (float)y);
                    coordinates.Add(coord);
                    reader.Read();
                }
                else if(reader.TokenType == JsonToken.EndArray)
                {
                    Path path = new Path(coordinates.ToArray());
                    paths.Add(path);
                    coordinates.Clear();
                    reader.Read();
                    if(reader.TokenType == JsonToken.EndArray)
                    {
                        Polygon poly = new Polygon(paths.ToArray());
                        polygons.Add(poly);
                        paths.Clear();
                        reader.Read();
                    }
                }
            }
            Geometry geometry = new Geometry(polygons.ToArray());
            reader.Read();
            return geometry;
        }
        public override bool CanWrite
        {
            get { return false; }
        }
    }

    public class CitiesConverter : JsonConverter<Cities>
    {
        public CitiesConverter() { }

        public override void WriteJson(JsonWriter writer, Cities value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override Cities ReadJson(JsonReader reader, Type objectType, Cities existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            List<City> cities = new List<City>();

            while ((string)reader.Value != "features") { reader.Read(); }
            reader.Read();
            while (reader.TokenType != JsonToken.EndArray)
            {
                City city = serializer.Deserialize<City>(reader);
                cities.Add(city);
            }
            while (reader.Read()) ;
            return new Cities(cities.ToArray());
        }
        public override bool CanWrite
        {
            get { return false; }
        }
    }

    public class CityConverter : JsonConverter<City>
    {
        public CityConverter() { }

        public override void WriteJson(JsonWriter writer, City value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override City ReadJson(JsonReader reader, Type objectType, City existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            while (reader.TokenType != JsonToken.PropertyName || (string)reader.Value != "properties") { reader.Read(); }
            while (reader.TokenType != JsonToken.PropertyName || (string)reader.Value != "name") { reader.Read(); }
            reader.Read();
            City city = new City();
            city.name = (string)reader.Value;
            while ((string)reader.Value != "adm0cap") { reader.Read(); }
            reader.Read();
            city.capital = Convert.ToBoolean(reader.Value);
            while (reader.TokenType != JsonToken.PropertyName || (string)reader.Value != "sov_a3") { reader.Read(); }
            reader.Read();
            city.sov_country = (string)reader.Value;
            while (reader.TokenType != JsonToken.PropertyName || (string)reader.Value!= "adm0_a3") { reader.Read(); }
            reader.Read();
            city.country = (string)reader.Value;
            while (reader.TokenType != JsonToken.PropertyName || (string)reader.Value != "latitude") { reader.Read(); }
            reader.Read();
            city.latitude = float.Parse(reader.Value.ToString());
            reader.Read();
            reader.Read();
            city.longitude = float.Parse(reader.Value.ToString());
            reader.Read();
            reader.Read();
            city.population = int.Parse(reader.Value.ToString());
            while (reader.TokenType != JsonToken.EndObject) { reader.Read(); }
            reader.Read();
            reader.Skip();
            reader.Read();
            reader.Skip();
            reader.Read();
            reader.Read();
            return city;
        }

        public override bool CanWrite
        {
            get { return false; }
        }
    }
}
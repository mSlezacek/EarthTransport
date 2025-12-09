using Data;
using System;
using UnityEditor;
using UnityEngine;
using HeightSampling;
using Helper;

public class CountriesGenerator : MonoBehaviour
{
    [SerializeField] Texture2D heightMap;
    [SerializeField] Texture2D forestMap;
    [SerializeField] TextAsset CountriesJson;
    [SerializeField] TextAsset CitiesJson;
    [SerializeField] Material countriesMaterial;
    [SerializeField] Material cityMat;
    [SerializeField] Countries countries;
    [SerializeField] Cities cities;

    [SerializeField] GameObject city_prefab;
    [SerializeField] GameObject forest_prefab;

    [SerializeField] float scale = 2f;
    [SerializeField] float maxErrorThreshold = 0.05f;
    [SerializeField] float radius = 1f;

    string path = "Assets/Meshes/";

    private void Start()
    {
        GenerateIndustry();
    }

#if UNITY_EDITOR
    public void SaveMesh()
    {
        countries = Deserialize.DeserializeCountries(CountriesJson);
        cities = Deserialize.DeserializeCities(CitiesJson);
        HeightSampling.HeightSampling.heightMap = heightMap;
        HeightSampling.HeightSampling.mat = countriesMaterial;
        HeightSampling.HeightSampling.scale = scale;
        HeightSampling.HeightSampling.maxErrorThreshold = maxErrorThreshold;
        HeightSampling.HeightSampling.r = radius;

        string[] adminCode = new string[countries.countries.Length];
        for(int i = 0; i < adminCode.Length; i++)
        {
            adminCode[i] = countries.countries[i].properties.code;
        }

        for (int i = 0; i < cities.cities.Length; i++)
        {
            City city = cities.cities[i];
            int index = Array.IndexOf(adminCode, city.country);
            if(index == -1)
            {
                index = Array.IndexOf(adminCode, city.sov_country);
            }
            if (city.capital)
            {
                countries.countries[index].capital = city;
            }
            else
            {
                countries.countries[index].cities.Add(city);
            }
        }

        GameObject gameObject;
        for (int i = 0; i < countries.countries.Length; i++)
        {
            gameObject = HeightSampling.HeightSampling.GenerateCountry(countries.countries[i]);
            gameObject.tag = "Country";
            AssetDatabase.CreateAsset(gameObject.GetComponent<MeshFilter>().sharedMesh, path + gameObject.name + ".asset");
            gameObject.AddComponent<CountryInfo>();
            CountryInfo countryInfo = gameObject.GetComponent<CountryInfo>();
            countryInfo.code = countries.countries[i].properties.code;
            countryInfo.population = countries.countries[i].properties.population;
            countryInfo.GDP = countries.countries[i].properties.GDP;

            gameObject.transform.parent = transform;
            //Destroy(gameObject);
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }
#endif

    public void CreateCities()
    {
        string[] adminCode = new string[transform.childCount];
        for (int i = 0; i < adminCode.Length; i++)
        {
            adminCode[i] = transform.GetChild(i).GetComponent<CountryInfo>().code;
        }

        for(int i = 0;i < cities.cities.Length;i++)
        {
            City city = cities.cities[i];
            int index = Array.IndexOf(adminCode, city.country);
            if (index == -1)
            {
                index = Array.IndexOf(adminCode, city.sov_country);
            }
            CreateCity(city).transform.parent = this.transform.GetChild(index).transform;

        }
    }

    GameObject CreateCity(City city)
    {
        float u = city.longitude;
        float v = city.latitude;
        Vector3 vec = new Vector3();
        vec = new Vector3(u, 0.0f, v);
        vec = Mapping.MapToSphere(vec, radius + heightMap.GetPixelBilinear(u / 360.0f + 0.5f, v / 180.0f + 0.5f).r);
        RaycastHit hit;
        GameObject ob = Instantiate(city_prefab);
        if (Physics.Raycast(vec*1.1f, -vec, out hit))
        {
            ob.transform.position = hit.point;
        }
        else
        {
            ob.transform.position = vec;
        }
        ob.transform.rotation = Quaternion.LookRotation(vec);
        ob.transform.Rotate(Vector3.right, 90.0f);
        ob.name = city.name;
        ob.GetComponent<MeshRenderer>().material = cityMat;
        ob.AddComponent<CityInfo>();
        CityInfo cityInfo = ob.GetComponent<CityInfo>();
        cityInfo.population = city.population;
        ob.tag = "City";

        return ob;
    }

    public void DeleteCities()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            GameObject country = transform.GetChild(i).gameObject;
            GameObject[] citiesList = new GameObject[country.transform.childCount];
            for(int j = 0; j < country.transform.childCount; j++)
            {
                citiesList[j] = country.transform.GetChild(j).gameObject;
            }
            for(int j = 0; j < citiesList.Length; j++)
            {
                DestroyImmediate(citiesList[j]);
            }
        }
    }

    void GenerateIndustry()
    {
        for(int i = 0; i < 150; i++)
        {
            RaycastHit hit;
            GameObject factory = Instantiate(forest_prefab);
            Vector3 pos;
            do
            {
                pos = UnityEngine.Random.onUnitSphere * radius * 11;
                Physics.Raycast(pos, -pos, out hit);
            }
            while (!IsValidPosition(hit));

            Vector3 n = hit.point.normalized;
            float u = Mathf.Atan2(n.z, n.x) / (2 * Mathf.PI) + 0.5f;
            float v = Mathf.Asin(n.y) / Mathf.PI + 0.5f;
            Color c = forestMap.GetPixelBilinear(u, v);
            factory.GetComponent<ForestInfo>().wood_production = c.g;
            factory.transform.position = hit.point;
            factory.transform.LookAt(Vector3.zero);
            factory.transform.Rotate(Vector3.right, -90f);
            factory.transform.parent = hit.collider.transform;
            factory.name = "Forest " + hit.collider.name;
        }
    }

    bool IsValidPosition(RaycastHit hit)
    {
        if(hit.collider == null) return false;
        if(hit.collider.tag != "Country") return false;

        Vector3 n = hit.point.normalized;
        float u = Mathf.Atan2(n.z, n.x) / (2 * Mathf.PI) + 0.5f;
        float v = Mathf.Asin(n.y) / Mathf.PI + 0.5f;
        Color c = forestMap.GetPixelBilinear(u, v);
        if (c.g < 0.1f)
        {
            return false;
        }

        Transform country = hit.collider.transform;
        for(int i = 0; i < country.childCount; i++)
        {
            Transform child = country.GetChild(i);
            if (child.tag != "Forest")
                continue;
            if (Vector3.Distance(child.position, hit.point) < 5.0f)
            {
                return false;
            }
        }

        return true;
    }
}

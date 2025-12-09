using Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Port_Script : MonoBehaviour
{
    public float wood;
    public float passengers;
    [SerializeField, Range(0.1f, 5.0f)]
    float radius;

    public int population_cities;
    public float wood_production;
    public int population_country;
    public float country_GDP;

    [SerializeField] int city_factor = 10000000;
    [SerializeField] int country_factor = 10000000;

    void Start()
    {
        UpdateInputs();
    }

    // Update is called once per frame
    void Update()
    {
        passengers += population_cities * Time.deltaTime / city_factor;
        passengers += population_country * Time.deltaTime / country_factor;
        wood += wood_production * Time.deltaTime;
    }

    void UpdateInputs()
    {
        GameObject country = transform.parent.gameObject;
        CountryInfo countryInfo = country.GetComponent<CountryInfo>();
        population_country = countryInfo.population;
        country_GDP = (float)countryInfo.GDP;
        population_cities = 0;
        wood_production = 0;
        for (int i = 0; i < country.transform.childCount; i++)
        {
            GameObject countryChild = country.transform.GetChild(i).gameObject;
            float distance = Vector3.Distance(countryChild.transform.position, this.transform.position);

            if(distance < radius)
            {
                if(countryChild.tag == "City")
                {
                    population_cities += countryChild.GetComponent<CityInfo>().population;
                }
                if(countryChild.tag == "Forest")
                {
                    wood_production += countryChild.GetComponent<ForestInfo>().wood_production;
                }
            }
        }
    }
}

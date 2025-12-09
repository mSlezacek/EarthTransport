using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class MouseHighlight : MonoBehaviour
{
    VisualElement root;
    VisualElement buttonsElem;
    Material originalMat;
    public Material highlightMatEarth;
    public Material highlightMatCity;
    MeshRenderer mr;
    public UIDocument UIDoc;
    [SerializeField] GameObject airport_prefab;
    [SerializeField] GameObject harbor_prefab;
    [SerializeField] GameObject airplane_prefab;
    [SerializeField] GameObject boat_prefab;
    bool disableRayCast = false;
    bool isCargo = false;

    string headline, first_line, second_line;

    List<Vector3> points;

    GameObject port1;
    GameObject port2;
    public enum ClickMode { Highlight, Airport, Harbor, AirRoute, WaterRoute}

    public ClickMode clickMode;

    private void Start()
    {
        root = UIDoc.rootVisualElement;
        buttonsElem = root.Q<VisualElement>("ButtonsElement");
        buttonsElem.RegisterCallback<MouseEnterEvent>(ButtonEnterCallback);
        buttonsElem.RegisterCallback<MouseLeaveEvent>(ButtonLeaveCallback);
        Button highlight = root.Q<Button>("Cursor");
        highlight.RegisterCallback<ClickEvent>(HighlightCallback);
        Button Airport = root.Q<Button>("Airport");
        Airport.RegisterCallback<ClickEvent>(AirportCallback);
        Button Harbor = root.Q<Button>("Harbor");
        Harbor.RegisterCallback<ClickEvent>(HarborCallback);
        Button Air_Route = root.Q<Button>("Air_Route");
        Air_Route.RegisterCallback<ClickEvent>(AirRouteCallback);
        Button Water_Route = root.Q<Button>("Water_Route");
        Water_Route.RegisterCallback<ClickEvent>(WaterRouteCallback);
        Button Storage_type = root.Q<Button>("Storage_Choice");
        Storage_type.RegisterCallback<ClickEvent>(ChoiceCallback);

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            root.Q<VisualElement>("CountryBox").style.visibility = Visibility.Hidden;

            LayerMask layerMask = ~LayerMask.GetMask("Water");
            if (clickMode == ClickMode.WaterRoute)
            {
                layerMask = Physics.AllLayers;
            }

            if (mr != null) { mr.material = originalMat; }
            RaycastHit hit;
            if (!disableRayCast && Physics.Raycast(ray, out hit, Mathf.Infinity, layerMask))
            {
                if (clickMode == ClickMode.Highlight)
                {
                    port1 = null;
                    ClickHighlight(hit);
                }
                else if (clickMode == ClickMode.Airport)
                {
                    port1 = null;
                    CreateAirport(hit);
                }
                else if (clickMode == ClickMode.Harbor)
                {
                    port1 = null;
                    CreateHarbor(hit);
                }
                else if (clickMode == ClickMode.AirRoute)
                {
                    if(port1 != null && port1.tag == "Harbor")
                    {
                        port1 = null;
                    }
                    CreateAirRoute(hit);
                }
                else if (clickMode == ClickMode.WaterRoute)
                {
                    if (port1 != null && port1.tag == "Airport")
                    {
                        port1 = null;
                    }
                    CreateWaterRoute(hit);
                }
            }
        }

    }

    void HighlightCallback(ClickEvent ev)
    {
        Debug.Log("Highlight");
        clickMode = ClickMode.Highlight;
    }
    void AirportCallback(ClickEvent ev)
    {
        Debug.Log("Airport");
        clickMode = ClickMode.Airport;
    }
    void HarborCallback(ClickEvent ev)
    {
        Debug.Log("Harbor");
        clickMode = ClickMode.Harbor;
    }
    void AirRouteCallback(ClickEvent ev)
    {
        Debug.Log("Air Route");
        clickMode = ClickMode.AirRoute;
    }
    void WaterRouteCallback(ClickEvent ev)
    {
        Debug.Log("Water Route");
        clickMode = ClickMode.WaterRoute;
    }


    void ChoiceCallback(ClickEvent ev)
    {
        isCargo = !isCargo;
        if (isCargo) Debug.Log("Cargo");
        else Debug.Log("Passengers");
        root.Q<Button>("Storage_Choice").text = isCargo ? "Cargo" : "Passengers";
    }

    void ButtonEnterCallback(MouseEnterEvent ev)
    {
        if (ev.target == buttonsElem)
        {
            disableRayCast = true;
        }
    }
    void ButtonLeaveCallback(MouseLeaveEvent ev)
    {
        if(ev.target == buttonsElem)
        {
            disableRayCast = false;
        }
    }

    void ClickHighlight(RaycastHit hit)
    {
        mr = hit.collider.GetComponent<MeshRenderer>();
        originalMat = mr.material;
        if (hit.collider.tag != "Untagged")
        {
            root.Q<VisualElement>("CountryBox").style.visibility = Visibility.Visible;
        }

        if (hit.collider.tag == "City")
        {
            mr.material = highlightMatCity;
            CityInfo cityInfo = hit.collider.GetComponent<CityInfo>();
            headline =  hit.collider.name;
            first_line = "Population: " + cityInfo.population;
            second_line = "";
        }
        else if (hit.collider.tag == "Country")
        {
            CountryInfo countryInfo = hit.collider.GetComponent<CountryInfo>();
            headline = hit.collider.name + " (" + countryInfo.code + ")";
            first_line = "Population: " + countryInfo.population;
            second_line = "GDP: " + countryInfo.GDP;
            mr.material = highlightMatEarth;
        }
        else if (hit.collider.tag == "Airport")
        {
            headline = hit.collider.name;
            first_line = "";
            second_line = "";
        }
        else if (hit.collider.tag == "Harbor")
        {
            headline = hit.collider.name;
            first_line = "";
            second_line = "";
        }
        else if (hit.collider.tag == "Airplane")
        {
            headline = "Airplane";
            first_line = "Profit: " + hit.collider.GetComponent<Airplane_Script>().routeProfit;
            second_line = "Cost: " + hit.collider.GetComponent<Airplane_Script>().routeCost;
        }
        else if (hit.collider.tag == "Boat")
        {
            headline = "Boat";
            first_line = "Profit: " + hit.collider.GetComponent<Boat_Script>().routeProfit;
            second_line = "Cost: " + hit.collider.GetComponent<Boat_Script>().routeCost;
        }
        else if (hit.collider.tag == "Forest")
        {
            headline = hit.collider.name;
            first_line = "Wood production: " + hit.collider.GetComponent<ForestInfo>().wood_production;
            second_line = "";
        }
        root.Q<Label>("Country").text = headline;
        root.Q<Label>("Population").text = first_line;
        root.Q<Label>("GDP").text = second_line;

    }

    void CreateAirport(RaycastHit hit)
    {
        if(hit.collider.tag != "Country")
        {
            return;
        }
        GameObject airport = Instantiate(airport_prefab);
        airport.name = hit.collider.name + " Airport";
        airport.transform.parent = hit.collider.transform;
        airport.transform.position = hit.point;
        airport.transform.LookAt(Vector3.zero);
        airport.transform.Rotate(Vector3.right, -90.0f);
        airport.tag = "Airport";
        airport.GetComponent<Port_Script>().enabled = true;
    }

    void CreateHarbor(RaycastHit hit)
    {
        if (hit.collider.tag != "Country")
        {
            return;
        }
        GameObject harbor = Instantiate(harbor_prefab);
        harbor.name = hit.collider.name + " Harbor";
        harbor.transform.parent = hit.transform;
        harbor.transform.position = hit.point;
        harbor.transform.LookAt(Vector3.zero);
        harbor.transform.Rotate(Vector3.right, -90f);
        harbor.tag = "Harbor";
    }


    void CreateAirRoute(RaycastHit hit)
    {
        if(hit.collider.tag == "Airport")
        {
            if (port1 == null)
            {
                port1 = hit.collider.gameObject;
            }
            else
            {
                if(port1 == hit.collider.gameObject)
                {
                    return;
                }
                port2 = hit.collider.gameObject;
                GameObject airplane = Instantiate(airplane_prefab);
                Airplane_Script airplane_Script = airplane.GetComponent<Airplane_Script>();
                airplane_Script.airport1 = port1;
                airplane_Script.airport2 = port2;

                if(isCargo) { airplane_Script.maxStorage = 30; }
                else { airplane_Script.maxPassengers = 90; }

                airplane.transform.parent = port1.transform.parent.parent;
                airplane.transform.rotation = port1.transform.rotation;
                airplane.transform.position = port1.transform.position * 1.0004f;
                airplane_Script.enabled = true;
                port1 = null; port2 = null;
            }
        }
    }
    void CreateWaterRoute(RaycastHit hit)
    {
        if(hit.collider.tag == "Harbor")
        {
            if (port1 == null)
            {
                points = new List<Vector3>();
                points.Add(hit.point);
                port1 = hit.collider.gameObject;
            }
            else
            {
                if (port1 == hit.collider.gameObject)
                {
                    return;
                }
                port2 = hit.collider.gameObject;
                GameObject boat = Instantiate(boat_prefab);
                Boat_Script boat_Script = boat.GetComponent<Boat_Script>();
                boat_Script.harbor1 = port1;
                boat_Script.harbor2 = port2;
                points.Add(hit.point);
                boat_Script.startingPoints = points.ToArray();

                if (isCargo) { boat_Script.maxStorage = 30; }
                else { boat_Script.maxPassengers = 90; }

                boat.transform.parent = this.transform;
                boat.transform.rotation = port1.transform.rotation;
                boat.transform.position = port1.transform.position * 1.0004f;
                boat_Script.enabled = true;
                port1 = null; port2 = null;
            }
        }
        else if (port1 != null && hit.collider.name == "Ocean")
        {
            points.Add(hit.point);
        }
    }
}

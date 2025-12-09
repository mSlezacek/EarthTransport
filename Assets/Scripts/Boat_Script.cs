using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boat_Script : MonoBehaviour
{
    public GameObject harbor1, harbor2;

    public Vector3[] startingPoints;

    public int maxStorage = 0;
    public int maxPassengers = 0;
    public int usedStorage = 0;
    public int usedPassengers = 0;

    public float routeCost;
    public float routeProfit;

    [SerializeField] float routeLength;
    [SerializeField] float velocity;
    float t = 0.0f;
    bool changedDirection = false;
    bool emptying = false;
    bool traveling = false;
    bool segmentChange = true;
    LineRenderer lr;
    Vector2 forward2D;

    private void Start()
    {
        lr = GetComponent<LineRenderer>();
        List<Vector3> points = new List<Vector3>();

        points.Add(startingPoints[0].normalized * 100);
        for (int j = 0; j < startingPoints.Length-1; j++)
        {
            for (int i = 1; i < 10; i++)
            {
                float t = i / 9.0f;
                Vector3 slerpedPoint = Vector3.Slerp(startingPoints[j].normalized, startingPoints[j+1].normalized, t);
                if (IntersectsGround(slerpedPoint.normalized * 100))
                {
                    Destroy(gameObject);
                    return;
                }
                points.Add(slerpedPoint.normalized * 100);
                routeLength += Vector3.Distance(points[points.Count - 1], points[points.Count - 2]);
            }
        }
        lr.positionCount = points.Count;
        lr.SetPositions(points.ToArray());

        float GDP1 = harbor1.GetComponent<Port_Script>().country_GDP / 1000000;
        float GDP2 = harbor2.GetComponent<Port_Script>().country_GDP / 1000000;

        routeProfit = (maxPassengers * 0.2f + maxStorage * 0.6f) * routeLength + (maxPassengers * 0.1f + maxStorage * 0.4f) *
            Mathf.Max(Mathf.Abs(GDP1 - GDP2), 10f);
        routeCost = routeLength * 19.5f;

    }

    private void Update()
    {
        if (traveling)
            Travel();
        else if (emptying)
            Unload();
        else
            LoadBoat();
    }

    bool IntersectsGround(Vector3 point)
    {
        RaycastHit hit;
        Physics.Raycast(point * 1.1f, -point, out hit);
        return hit.collider.name != "Ocean" && hit.collider.tag != "Boat"
            && hit.collider.tag != "Harbor" && hit.collider.tag != "City";
    }

    void Travel()
    {
        Vector3 n = transform.position.normalized;
        float u = Mathf.Atan2(n.z, n.x) / (2 * Mathf.PI) + 0.5f;
        float v = Mathf.Asin(n.y) / Mathf.PI + 0.5f;
        CloudsMovement wind = transform.parent.GetComponent<CloudsMovement>();
        Color c = wind.lowWind[wind.texIndex].GetPixelBilinear(u, v);
        u = c.r - 0.5f;
        v = c.g - 0.5f;
        Vector2 windVec = new Vector2(u, v);

        if (t > lr.positionCount - 1)
        {
            t = lr.positionCount - 1.05f;
            velocity = -velocity;
            traveling = false;
            changedDirection = true;
        }
        else if (t < 0)
        {
            t = 0;
            velocity = -velocity;
            traveling = false;
            changedDirection = false;
        }
        int segment = (int)Mathf.Floor(t);
        float segmentLength = Vector3.Distance(lr.GetPosition(segment), lr.GetPosition(segment + 1));

        if (segmentChange)
        {
            segmentChange = false;
            n = lr.GetPosition(segment+1).normalized;
            u = Mathf.Atan2(n.z, n.x) / (2 * Mathf.PI) + 0.5f;
            v = Mathf.Asin(n.y) / Mathf.PI + 0.5f;

            Vector2 a = new Vector2(u, v);

            n = lr.GetPosition(segment).normalized;
            u = Mathf.Atan2(n.z, n.x) / (2 * Mathf.PI) + 0.5f;
            v = Mathf.Asin(n.y) / Mathf.PI + 0.5f;

            Vector2 b = new Vector2(u, v);

            forward2D = (a - b).normalized;
            // don't change forward2D rotation, negative velocity solves that;
        }

        float influenced_velocity = velocity + Vector2.Dot(windVec.normalized, forward2D) * windVec.magnitude;
        t += influenced_velocity * Time.deltaTime / segmentLength;
        if((int)Mathf.Floor(t) != segment)
        {
            segmentChange = true;
        }
        Vector3 newPos = Vector3.Lerp(lr.GetPosition(segment), lr.GetPosition(segment + 1), t - segment);
        if (velocity > 0)
        {
            transform.LookAt(lr.GetPosition(segment + 1), transform.position);
        }
        else
        {
            transform.LookAt(lr.GetPosition(segment), transform.position);
        }
        transform.position = newPos;
    }

    void LoadBoat()
    {
        Port_Script harbor_scr;
        if (changedDirection)
        {
            harbor_scr = harbor2.GetComponent<Port_Script>();
        }
        else
        {
            harbor_scr = harbor1.GetComponent<Port_Script>();
        }
        int availablePassengers = Mathf.FloorToInt(
            Mathf.Clamp(harbor_scr.passengers, 0f, maxPassengers - usedPassengers));
        usedPassengers += availablePassengers;
        harbor_scr.passengers -= availablePassengers;
        int availableCargo = Mathf.FloorToInt(
            Mathf.Clamp(harbor_scr.wood, 0f, maxStorage - usedStorage));
        usedStorage += availableCargo;
        harbor_scr.wood -= availableCargo;
        if (maxStorage > 0 && harbor_scr.wood_production == 0)
        {
            traveling = true;
        }
        if (usedStorage == maxStorage && usedPassengers == maxPassengers)
        {
            traveling = true;
            emptying = true;
        }
    }


    void Unload()
    {
        usedPassengers = 0;
        usedStorage = 0;
        emptying = false;
    }

}

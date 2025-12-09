using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Airplane_Script : MonoBehaviour
{
    public GameObject airport1, airport2;
    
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
    bool inAir = false;
    LineRenderer lr;
    Vector2 forward2D;

    // don't negate forward2D, negative velocity solves the problem

    // Start is called before the first frame update
    void Start()
    {
        lr = GetComponent<LineRenderer>();
        lr.positionCount = 25;
        Vector3[] points = new Vector3[lr.positionCount];
        float radius1 = airport1.transform.position.magnitude;
        float radius2 = airport2.transform.position.magnitude;
        float simpleDistance = Vector3.Distance(airport1.transform.position, airport2.transform.position);
        for (int i = 0; i < points.Length; i++)
        {
            float t = i / (float)(lr.positionCount - 1);
            Vector3 slerpedPoint = Vector3.Slerp(airport1.transform.position.normalized, airport2.transform.position.normalized, t);

            float scale = Mathf.Lerp(1, 1.2f, Mathf.Sin(Mathf.PI * t) * simpleDistance / 200.0f);
            points[i] = slerpedPoint.normalized * Mathf.Lerp(radius1, radius2, t) * scale;
            if (i > 0)
            {
                routeLength += Vector3.Distance(points[i], points[i - 1]);
            }
        }

        Vector3 n = airport2.transform.position.normalized;
        float u = Mathf.Atan2(n.z, n.x) / (2 * Mathf.PI) + 0.5f;
        float v = Mathf.Asin(n.y) / Mathf.PI + 0.5f;

        Vector2 a = new Vector2 (u, v);

        n = airport1.transform.position.normalized;
        u = Mathf.Atan2(n.z, n.x) / (2 * Mathf.PI) + 0.5f;
        v = Mathf.Asin(n.y) / Mathf.PI + 0.5f;

        Vector2 b = new Vector2(u, v);

        forward2D = (a - b).normalized;

        lr.SetPositions(points);

        float GDP1 = airport1.GetComponent<Port_Script>().country_GDP / 1000000;
        float GDP2 = airport2.GetComponent<Port_Script>().country_GDP / 1000000;

        routeProfit = (maxPassengers * 0.3f + maxStorage * 0.8f) * routeLength + (maxPassengers * 0.1f + maxStorage * 0.5f)
            * Mathf.Max(Mathf.Abs(GDP1 - GDP2), 10f);
        routeCost = 20 + routeLength * 25.5f;
    }

    // Update is called once per frame
    void Update()
    {
        if (inAir)
            Flight();
        else if (emptying)
            UnloadPlane();
        else
            LoadPlane();
    }

    void Flight()
    {
        Vector3 n = transform.position.normalized;
        float u = Mathf.Atan2(n.z, n.x) / (2 * Mathf.PI) + 0.5f;
        float v = Mathf.Asin(n.y) / Mathf.PI + 0.5f;
        CloudsMovement wind = transform.parent.GetComponent<CloudsMovement>();
        Color c = wind.highWind[wind.texIndex].GetPixelBilinear(u, v);
        u = c.r * 12 - 6f;
        v = c.g * 12 - 6f;
        Vector2 windVec = new Vector2(u, v);
        float influenced_velocity = velocity + Vector2.Dot(windVec.normalized, forward2D) * windVec.magnitude;
        t += influenced_velocity * Time.deltaTime / routeLength;

        if (t > lr.positionCount - 1)
        {
            t = lr.positionCount - 1.05f;
            velocity = -velocity;
            inAir = false;
            changedDirection = true;
        }
        else if (t < 0)
        {
            t = 0f;
            velocity = -velocity;
            inAir = false;
            changedDirection = false;
        }
        int segment = (int)Mathf.Floor(t);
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

    void LoadPlane()
    {
        Port_Script airport_scr;
        if (changedDirection)
        {
            airport_scr = airport2.GetComponent<Port_Script>();
        }
        else
        {
            airport_scr = airport1.GetComponent<Port_Script>();
        }
        int availablePassengers = Mathf.FloorToInt(
            Mathf.Clamp(airport_scr.passengers, 0f, maxPassengers - usedPassengers));
        usedPassengers += availablePassengers;
        airport_scr.passengers -= availablePassengers;
        int availableCargo = Mathf.FloorToInt(
            Mathf.Clamp(airport_scr.wood, 0f, maxStorage - usedStorage));
        usedStorage += availableCargo;
        airport_scr.wood -= availableCargo;
        if(maxStorage > 0 && airport_scr.wood_production == 0)
        {
            inAir = true;
        }
        if (usedStorage == maxStorage && usedPassengers == maxPassengers)
        {
            inAir = true;
            emptying = true;
        }
    }

    void UnloadPlane()
    {
        if(changedDirection)
        {
            transform.position = airport2.transform.position*1.0005f;
            transform.rotation = airport2.transform.rotation;
        }
        else
        {
            transform.position = airport1.transform.position * 1.0005f;
            transform.rotation = airport1.transform.rotation;
        }
        usedPassengers = 0;
        usedStorage = 0;
        emptying = false;
    }
}

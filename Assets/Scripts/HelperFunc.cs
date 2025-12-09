using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Helper
{
    public class Mapping
    {
        public static Vector3 MapToSphere(Vector3 vertice, float r)
        {
                float theta = Mathf.PI * (vertice.x) / 180;
                float phi = Mathf.PI * (vertice.z) / 180;
                vertice = new Vector3(r * Mathf.Cos(theta) * Mathf.Cos(phi), r * Mathf.Sin(phi),
                    r * Mathf.Sin(theta) * Mathf.Cos(phi)) * (vertice.y + r);
            return vertice;
        }
    }
}
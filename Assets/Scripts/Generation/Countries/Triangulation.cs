using System.Collections;
using System.Collections.Generic;
using TriangleNet.Meshing.Algorithm;
using TriangleNet.Geometry;
using UnityEngine;
using TriangleNet.Meshing;
using TriangleNet;
using TriangleNet.Topology;

public class Triangulation : MonoBehaviour
{
    List<List<Vector3>> points = new List<List<Vector3>>();
    IMesh mesh;

    public static TriangleNet.Mesh triangulate(List<Vector2> points, List<Vector2> innerPoints, List<List<Vector2>> holes)
    {
        Polygon polygon = new Polygon();
        for (int i = 0; i < points.Count; i++)
        {
            polygon.Add(new Vertex(points[i].x, points[i].y));

            if (i == points.Count - 1)
            {
                polygon.Add(new Segment(new Vertex(points[i].x, points[i].y), new Vertex(points[0].x, points[0].y)));
            }
            else
            {
                polygon.Add(new Segment(new Vertex(points[i].x, points[i].y), new Vertex(points[i+1].x, points[i+1].y)));
            }
        }

        for(int i = 0; i < holes.Count; i++)
        {
            List<Vertex> vertices = new List<Vertex>();
            for(int j = 0;  j < holes[i].Count; j++)
            {
                vertices.Add(new Vertex(holes[i][j].x, holes[i][j].y));
            }
            polygon.Add(new Contour(vertices), true);
        }

        if(innerPoints.Count > 0)
        {
            polygon.Points.AddRange(Vector2ToVertex(innerPoints.ToArray()));
        }

        var mesh = (TriangleNet.Mesh)polygon.Triangulate();

        return mesh;
    }

    public static Vertex Vector2ToVertex(Vector2 v)
    {
        return new Vertex(v.x, v.y);
    }
    public static Vertex[] Vector2ToVertex(Vector2[] vs)
    {
        Vertex[] result = new Vertex[vs.Length];
        for(int i = 0; i < vs.Length; i++)
        {
            result[i] = new Vertex(vs[i].x, vs[i].y);
        }
        return result;
    }
}

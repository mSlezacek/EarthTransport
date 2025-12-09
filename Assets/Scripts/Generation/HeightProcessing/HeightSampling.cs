using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Data;
using TriangleNet.Topology;
using TriangleNet.Geometry;
using TriangleNet.Smoothing;
using Helper;

namespace HeightSampling
{
    public class HeightSampling : MonoBehaviour
    {

        public static Texture2D heightMap;
        public static float scale = 2.5f;
        public static Material mat;
        public static float maxErrorThreshold = 0.05f;
        public static float r = 1f;

        public static GameObject GenerateCountry(Country country)
        {
            Mesh finalMesh = new Mesh();
            GameObject go = new GameObject();
            go.name = country.properties.name;
            MeshFilter mf = go.AddComponent<MeshFilter>();
            go.AddComponent<MeshCollider>();
            go.AddComponent<MeshRenderer>();

            List<Vector2> points = new List<Vector2>();
            List<Vector2> innerPoints = new List<Vector2>();
            List<List<Vector2>> holes = new List<List<Vector2>>();
            float minX = 181, maxX = 0, minY = 91, maxY = 0;

            Geometry geometry = country.geometry;

            CombineInstance[] submeshes = new CombineInstance[geometry.polygons.Length];

            for (int k = 0; k < geometry.polygons.Length; k++)
            {
                points.Clear();
                Path path = geometry.polygons[k].paths[0];
                for (int j = 0; j < path.coords.Length; j++)
                {
                    points.Add(new Vector2(path.coords[j].latitude, path.coords[j].longitude));
                    if (path.coords[j].latitude < minX)
                    {
                        minX = path.coords[j].latitude;
                    }
                    else if (path.coords[j].latitude > maxX)
                    {
                        maxX = path.coords[j].latitude;
                    }
                    if (path.coords[j].longitude < minY)
                    {
                        minY = path.coords[j].longitude;
                    }
                    else if (path.coords[j].longitude > maxY)
                    {
                        maxY = path.coords[j].longitude;
                    }
                }
                List<Vector2> hole = new List<Vector2>();
                holes.Clear();
                for (int i = 1; i < geometry.polygons[k].paths.Length; i++)
                {
                    hole.Clear();
                    path = geometry.polygons[k].paths[i];
                    for (int j = 0; j < path.coords.Length; j++)
                    {
                        hole.Add(new Vector2(path.coords[j].latitude, path.coords[j].longitude));
                    }
                    holes.Add(new List<Vector2>(hole));
                }

                innerPoints.Clear();
                float stepX = Mathf.Min((maxX - minX) / 15.0f, 2.0f);
                float stepZ = Mathf.Min((maxY - minY) / 15.0f, 2.0f);
                for (float z = minY; z <= maxY; z += stepZ)
                {
                    for (float x = minX; x <= maxX; x += stepX)
                    {
                        if (checkInside(new Vector2(x, z), points))
                        {
                            innerPoints.Add(new Vector2(x, z));
                        }
                    }
                }

                List<Vector3> vertices;
                List<int> triangles;
                Vector3[] outVertices;
                List<int> outTriangles;
                var mesh = Triangulation.triangulate(points, innerPoints, holes);
                MakeMesh(mesh, out vertices, out triangles);
                Refine(vertices, triangles, points, innerPoints, holes, out outVertices, out outTriangles);

                Mesh subMesh = new Mesh();
                subMesh.SetVertices(outVertices);
                subMesh.SetTriangles(outTriangles, 0);

                submeshes[k].mesh = subMesh;
            }
            finalMesh.CombineMeshes(submeshes, true, false);

            Vector2[] uvs = new Vector2[finalMesh.vertices.Length];
            for (int i = 0; i < uvs.Length; i++)
            {
                uvs[i] = new Vector2(finalMesh.vertices[i].x / 360f + 0.5f, finalMesh.vertices[i].z / 180f + 0.5f);
            }
            finalMesh.uv = uvs;
            Vector3[] newVertPos = new Vector3[finalMesh.vertices.Length];
            for (int i = 0; i < finalMesh.vertices.Length; i++)
            {
                newVertPos[i] = Mapping.MapToSphere(finalMesh.vertices[i], r);
            }
            finalMesh.vertices = newVertPos;
            finalMesh.RecalculateNormals();
            finalMesh.RecalculateTangents();
            finalMesh.RecalculateBounds();
            finalMesh.Optimize();
            go.GetComponent<MeshCollider>().sharedMesh = finalMesh;
            go.GetComponent<MeshFilter>().sharedMesh = finalMesh;
            go.GetComponent<MeshRenderer>().material = mat;

            return go;
        }

        static void MakeMesh(TriangleNet.Mesh mesh, out List<Vector3> vertices, out List<int> triangles)
        {
            IEnumerator<Triangle> triEnumerator = mesh.Triangles.GetEnumerator();
            vertices = new List<Vector3>();
            triangles = new List<int>();
            while (triEnumerator.MoveNext())
            {
                Triangle t = triEnumerator.Current;
                for (int i = 2; i >= 0; i--)
                {
                    Vector3 v = AssignHeight(t.GetVertex(i));
                    int index = vertices.IndexOf(v);
                    if (index == -1)
                    {
                        vertices.Add(v);
                        triangles.Add(vertices.Count - 1);
                    }
                    else
                    {
                        triangles.Add(index);
                    }
                }
            }
        }

        static Vector3 AssignHeight(TriangleNet.Geometry.Vertex vertex)
        {
            return new Vector3((float)vertex.X,
                heightMap.GetPixelBilinear((float)vertex.X / 360 + 0.5f, (float)vertex.Y / 180 + 0.5f).r * scale,
                (float)vertex.Y);
        }

        static bool checkInside(Vector2 p, List<Vector2> points)
        {
            Vector2 infPt = new Vector2(9999, p.y);
            int count = 0;
            for (int i = 1; i < points.Count; i++)
            {
                if (isIntersect(points[i], points[i - 1], p, infPt))
                {
                    count++;
                }
            }
            if (isIntersect(points[0], points[points.Count - 1], p, infPt))
            {
                count++;
            }
            return count % 2 == 1;
        }

        static bool isIntersect(Vector2 l1, Vector2 l2, Vector2 p, Vector2 infPt)
        {
            int dir1 = direction(l1, l2, p);
            int dir2 = direction(l1, l2, infPt);
            int dir3 = direction(p, infPt, l1);
            int dir4 = direction(p, infPt, l2);

            if (dir1 != dir2 && dir3 != dir4)
            {
                return true;
            }
            return false;
        }

        static int direction(Vector2 a, Vector2 b, Vector2 c)
        {
            float val = (b.y - a.y) * (c.x - b.x) - (b.x - a.x) * (c.y - b.y);

            if (val == 0)
            {
                return 0;
            }
            if (val < 0)
            {
                return 2;
            }
            return 1;
        }

        static void Refine(List<Vector3> vertices, List<int> triangles, List<Vector2> points,
            List<Vector2> innerPoints, List<List<Vector2>> holes,
            out Vector3[] outVertices, out List<int> outTriangles)
        {
            bool finished = false;
            float startTime = Time.time;
            while (!finished)
            {
                finished = true;
                for (int i = 2; i < triangles.Count; i += 3)
                {
                    Vector3 v0 = vertices[triangles[i - 2]];
                    Vector3 v1 = vertices[triangles[i - 1]];
                    Vector3 v2 = vertices[triangles[i]];

                    Vector3[] candidates = new Vector3[4];
                    candidates[0] = GetTriangleCenter(v0, v1, v2);
                    candidates[1] = GetEdgeCenter(v0, v2);
                    candidates[2] = GetEdgeCenter(v0, v1);
                    candidates[3] = GetEdgeCenter(v1, v2);

                    float maxError = GetError(candidates[0]);
                    int maxErrorIndex = 0;
                    float error;
                    for (int j = 1; j < 4; j++)
                    {
                        error = GetError(candidates[j]);
                        if (error > maxError)
                        {
                            maxErrorIndex = j;
                            maxError = error;
                        }
                    }
                    if (maxError < maxErrorThreshold)
                    {
                        continue;
                    }
                    finished = false;

                    int i0 = 0, i1 = 0, i2 = 0;
                    if (maxErrorIndex != 0)
                    {
                        i0 = points.IndexOf(v0);
                        i1 = points.IndexOf(v1);
                        i2 = points.IndexOf(v2);
                    }
                    if (maxErrorIndex == 1 && i0 != -1 && i2 != -1)
                    {
                        points.Insert(Mathf.Max(i0, i2), new Vector2(candidates[maxErrorIndex].x, candidates[maxErrorIndex].z));
                    }
                    else if (maxErrorIndex == 2 && i0 != -1 && i1 != -1)
                    {
                        points.Insert(Mathf.Max(i0, i1), new Vector2(candidates[maxErrorIndex].x, candidates[maxErrorIndex].z));
                    }
                    else if (maxErrorIndex == 3 && i1 != -1 && i2 != -1)
                    {
                        points.Insert(Mathf.Max(i1, i2), new Vector2(candidates[maxErrorIndex].x, candidates[maxErrorIndex].z));
                    }
                    else
                    {
                        innerPoints.Add(new Vector2(candidates[maxErrorIndex].x, candidates[maxErrorIndex].z));
                    }
                }
                var mesh = Triangulation.triangulate(points, innerPoints, holes);
                MakeMesh(mesh, out vertices, out triangles);
            }

            outVertices = vertices.ToArray();
            outTriangles = triangles;
        }

        static Vector3 GetEdgeCenter(Vector3 v0, Vector3 v1)
        {
            return new Vector3((v0.x + v1.x) / 2, (v0.y + v1.y) / 2, (v0.z + v1.z) / 2);
        }
        static Vector3 GetTriangleCenter(Vector3 v0, Vector3 v1, Vector3 v2)
        {
            return new Vector3((v0.x + v1.x + v2.x) / 3, (v0.y + v1.y + v2.y) / 3, (v0.z + v1.z + v2.z) / 3);
        }
        static float GetError(Vector3 v)
        {
            return Mathf.Abs(v.y - heightMap.GetPixelBilinear(v.x / 360 + 0.5f, v.z / 180 + 0.5f).r * scale);
        }

    }
}
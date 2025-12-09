using ProceduralMeshes;
using ProceduralMeshes.Generators;
using ProceduralMeshes.Streams;
using Unity.Collections;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ProceduralSurface : MonoBehaviour
{
    static AdvancedMeshJobScheduleDelegate[] jobs =
    {
        MeshJob<SquareGrid, SingleStream>.ScheduleParallel,
        MeshJob<SharedSquareGrid, SingleStream>.ScheduleParallel,
        MeshJob<UVSphere, SingleStream>.ScheduleParallel,
    };

    public enum MeshType
    {
        SquareGrid, SharedSquareGrid, UVSphere
    };

    public enum MaterialMode
    {
        Flat, LatLonMap, CubeMap
    };

    [System.Flags]
    public enum GizmoMode
    {
        Nothing = 0, Vertices = 1, Normals = 0b10, Tangents = 0b100, Bounds = 0b1000
    };

    [SerializeField]
    MaterialMode material;

    [SerializeField]
    Material[] materials;

    [SerializeField]
    GizmoMode gizmos;

    [SerializeField]
    MeshType meshType;

    [SerializeField, Range(1, 1000)]
    int resolution = 1;

    [SerializeField]
    Texture2D heightMap;

    Mesh mesh;

    Vector3[] vertices, normals;

    Vector4[] tangents;

    Bounds bounds;


    private void Awake()
    {
        mesh = new Mesh
        {
            name = "Procedural Mesh"
        };
        GetComponent<MeshFilter>().mesh = mesh;
    }

    NativeArray<int> heights;


    void GenerateMesh()
    {
        heights = new NativeArray<int>(heightMap.height * heightMap.width, Allocator.TempJob);
        for (int y = 0; y < heightMap.height; y++)
        {
            for (int x = 0; x < heightMap.width; x++)
            {
                heights[heightMap.width * y + x] = (int)(heightMap.GetPixel(x, y).r * 255);
            }
        }
        SurfaceJob surfaceJob = new SurfaceJob()
        {
            height = heights
        };

        Mesh.MeshDataArray meshDataArray = Mesh.AllocateWritableMeshData(1);
        Mesh.MeshData meshData = meshDataArray[0];
        SurfaceJob.ScheduleParallel(meshData, heights, heightMap.height, heightMap.width, resolution,
            jobs[(int)meshType](mesh, meshData, resolution, default, Vector3.up, true)).Complete();
        Mesh.ApplyAndDisposeWritableMeshData(meshDataArray, mesh);
    }

    private void OnValidate() => enabled = true;

    private void Update()
    {
        GenerateMesh();
        enabled = false;

        vertices = null;
        normals = null;
        tangents = null;
        GetComponent<MeshRenderer>().material = materials[(int)material];
    }

    private void OnDrawGizmos()
    {
        if (gizmos == GizmoMode.Nothing || mesh == null) return;

        bool drawVertices = (gizmos & GizmoMode.Vertices) != 0;
        bool drawNormals = (gizmos & GizmoMode.Normals) != 0;
        bool drawTangents = (gizmos & GizmoMode.Tangents) != 0;
        bool drawBounds = (gizmos & GizmoMode.Bounds) != 0;

        if (vertices == null) vertices = mesh.vertices;
        if (drawNormals && normals == null) normals = mesh.normals;
        if (drawTangents && tangents == null) tangents = mesh.tangents;
        if (drawBounds) bounds = mesh.bounds;

        Transform t = transform;
        for (int i = 0; i < vertices.Length; i++) 
        {
            Vector3 position = t.TransformPoint(vertices[i]);
            if (drawVertices)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawSphere(position, 1f);
            }
            if (drawNormals)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawRay(position, t.TransformDirection(normals[i]) * 0.1f);
            }
            if (drawTangents)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawRay(position, t.TransformDirection(tangents[i]) * 0.1f);
            }
            if (drawBounds)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireCube(bounds.center, bounds.size);
            }
        }
    }
}
using ProceduralMeshes;
using ProceduralMeshes.Generators;
using ProceduralMeshes.Streams;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using Unity.VisualScripting;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ProceduralMesh : MonoBehaviour
{
    static MeshJobScheduleDelegate job = MeshJob<UVSphere, SingleStream>.ScheduleParallel;

    public enum MeshType
    {
        SquareGrid, SharedSquareGrid, UVSphere
    };

    [SerializeField]
    Material sphereMaterial;

    [SerializeField, Range(1, 100)]
    int resolution = 1;

    Mesh mesh;

    Vector3[] vertices, normals;

    Vector4[] tangents;

    Bounds bounds;


    public void GenerateMesh()
    {
        mesh = new Mesh
        {
            name = "Procedural Mesh"
        };
        GetComponent<MeshFilter>().mesh = mesh;
        this.AddComponent<SphereCollider>();
        GetComponent<SphereCollider>().radius = 1;

        Mesh.MeshDataArray meshDataArray = Mesh.AllocateWritableMeshData(1);
        Mesh.MeshData meshData = meshDataArray[0];

        job(mesh, meshData, resolution, default).Complete();
        Mesh.ApplyAndDisposeWritableMeshData(meshDataArray, mesh);
    }

}
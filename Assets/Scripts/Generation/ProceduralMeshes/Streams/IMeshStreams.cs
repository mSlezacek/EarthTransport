using UnityEngine;
using Unity.Mathematics;

namespace ProceduralMeshes
{
    public interface IMeshStreams
    {
        void Setup(Mesh.MeshData meshData, Bounds bounds, int VertexCount, int IndexCount);
        void SetVertex(int index, Vertex data);
        void SetTriangle(int index, int3 triangle);
    }
}

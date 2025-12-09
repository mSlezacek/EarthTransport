using Unity.Burst;
using Unity.Jobs;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

using ProceduralMeshes.Streams;

using static Unity.Mathematics.math;

[BurstCompile(FloatPrecision.Standard, FloatMode.Fast, CompileSynchronously = true)]
public struct SurfaceJob : IJobFor
{
    struct Vertex4
    {
        public SingleStream.Stream0 v0, v1, v2, v3;
    }

    NativeArray<Vertex4> vertices;

    [NativeDisableParallelForRestriction]
    public NativeArray<int> height;

    int mapHeight, mapWidth;

    float scale => 0.00005f;
    public void Execute (int i)
    {
        Vertex4 v = vertices[i];
        float4x2 p = transpose(float2x4(
            v.v0.texCoord0, v.v1.texCoord0, v.v2.texCoord0, v.v3.texCoord0));
        int4x2 mapPos = int4x2((int4)(p.c0 * mapWidth), (int4)(p.c1 * mapHeight));
        int4 index = max(max(mapPos.c1 - 1, (int4)0) * mapWidth + mapPos.c0 - 1, (int4)0);

        v.v0.position.y = height[index.x] * scale;
        v.v1.position.y = height[index.y] * scale;
        v.v2.position.y = height[index.z] * scale;
        v.v3.position.y = height[index.w] * scale;
        vertices[i] = v;

    }

    public static JobHandle ScheduleParallel(Mesh.MeshData meshData, NativeArray<int> heights,
        int mapHeight, int mapWidth, int resolution,
        JobHandle dependency) => new SurfaceJob()
        {
            mapHeight = mapHeight, mapWidth = mapWidth,
            height = heights,
            vertices = meshData.GetVertexData<SingleStream.Stream0>().Reinterpret<Vertex4>(12 * 4)
        }.ScheduleParallel(meshData.vertexCount / 4, resolution, dependency);
}
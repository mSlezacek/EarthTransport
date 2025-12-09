using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(ProceduralMesh))]
public class OceanEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        ProceduralMesh proceduralMesh = (ProceduralMesh)target;

        if (GUILayout.Button("Generate Mesh"))
        {
            proceduralMesh.GenerateMesh();
        }
    }
}


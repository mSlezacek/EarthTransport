using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(CountriesGenerator))]
public class CountriesGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        CountriesGenerator countriesGenerator = (CountriesGenerator)target;

        if(GUILayout.Button("Save Mesh"))
        {
            countriesGenerator.SaveMesh();
        }
        if(GUILayout.Button("Create Cities"))
        {
            countriesGenerator.CreateCities();
        }
        if (GUILayout.Button("Delete Cities"))
        {
            countriesGenerator.DeleteCities();
        }

    }
}


using UnityEditor;
using UnityEngine;
using System.IO;
using System.Collections.Generic;
using Data;
using System;

public class JsonToTextureEditor
{
    [MenuItem("JsonToTexture/Create Cloud Coverage PNG")]
    private static void CloudCoveragePNG()
    {
        string[] selectedAssetPaths = Selection.assetGUIDs;

        foreach (var assetPath in selectedAssetPaths)
        {
            string fullPath = AssetDatabase.GUIDToAssetPath(assetPath);

            if (fullPath.EndsWith(".json"))
            {
                Texture2D[] textures = JSONToTextures(fullPath, CloudConversion);
                for (int i = 0; i < textures.Length; i++)
                {
                    string texturePath = fullPath.Replace(".json", i + ".png");
                    File.WriteAllBytes(texturePath, ImageConversion.EncodeToPNG(textures[i]));


                    Debug.Log($"Texture created from JSON: {texturePath}");
                }
            }
            else
            {
                Debug.LogWarning("Selected file is not a JSON file.");
            }
        }
        AssetDatabase.Refresh();
    }
    [MenuItem("JsonToTexture/Create Wind PNG")]
    private static void WindPNG()
    {
        string[] selectedAssetPaths = Selection.assetGUIDs;

        foreach (var assetPath in selectedAssetPaths)
        {
            string fullPath = AssetDatabase.GUIDToAssetPath(assetPath);

            if (fullPath.EndsWith(".json"))
            {
                Texture2D[] textures = JSONToTextures(fullPath, WindConversion);
                for (int i = 0; i < textures.Length; i += 2)
                {
                    Texture2D wind = new Texture2D(textures[i].width, textures[i].height);
                    for (int pW = 0; pW < wind.width; pW++)
                    {
                        for (int pH = 0; pH < wind.height; pH++)
                        {
                            wind.SetPixel(pW, pH, new Color(textures[i].GetPixel(pW, pH).r,
                                                            textures[i + 1].GetPixel(pW, pH).r, 0.0f));
                        }
                    }
                    string texturePath = fullPath.Replace(".json", (i) + ".png");
                    File.WriteAllBytes(texturePath, ImageConversion.EncodeToPNG(wind));


                    Debug.Log($"Texture created from JSON: {texturePath}");
                }
            }
            else
            {
                Debug.LogWarning("Selected file is not a JSON file.");
            }
        }
        AssetDatabase.Refresh();
    }

    [MenuItem("JsonToTexture/Create Rain PNG")]
    private static void RainPNG()
    {
        string[] selectedAssetPaths = Selection.assetGUIDs;

        foreach (var assetPath in selectedAssetPaths)
        {
            string fullPath = AssetDatabase.GUIDToAssetPath(assetPath);

            if (fullPath.EndsWith(".json"))
            {
                Texture2D[] textures = JSONToTextures(fullPath, RainConversion);
                for (int i = 0; i < textures.Length; i++)
                {
                    string texturePath = fullPath.Replace(".json", i + ".png");
                    File.WriteAllBytes(texturePath, ImageConversion.EncodeToPNG(textures[i]));


                    Debug.Log($"Texture created from JSON: {texturePath}");
                }
            }
            else
            {
                Debug.LogWarning("Selected file is not a JSON file.");
            }
        }
        AssetDatabase.Refresh();
    }

    private static Texture2D[] JSONToTextures(string path, Func<float, float> conversionFunc)
    {
        Map[] maps = Deserialize.DeserializeMap(path).ToArray();
        Texture2D[] textures = new Texture2D[maps.Length];
        for (int i = 0; i < maps.Length; i++)
        {
            Map map = maps[i];
            Texture2D loadedTexture = new Texture2D(map.header.nx, map.header.ny);
            int sizeX = map.header.nx;
            int sizeY = map.header.ny;
            float[] data = map.data;
            for (int y = 0; y < sizeY; y++)
            {
                for (int x = 0; x < sizeX; x++)
                {
                    float value = data[y * sizeX + x];
                    if (value != value) // checks for NaN
                    {
                        value = 0.3f;
                    }
                    else
                    {
                        value = conversionFunc(value);
                    }
                    
                    Color color = new Color(value, value, value, value);
                    loadedTexture.SetPixel(x, y, color);
                }
            }
            loadedTexture.Apply();
            textures[i] = loadedTexture;
        }
        return textures;
    }

    private static float WindConversion(float value)
    {
        return Mathf.Min((value + 25.0f) / 50.0f, 1.0f);
    }

    private static float CloudConversion(float value)
    {
        value /= 100.0f;
        if(value < 0.9f)
        {
            value = 0.0f;
        }
        return value;
    }

    private static float RainConversion(float value)
    {
        return value * 10000;
    }
}
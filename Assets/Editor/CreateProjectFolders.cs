using System.IO;
using UnityEditor;
using UnityEngine;

public static class CreateProjectFolders
{
    [MenuItem("Tools/Create Project Folders")]
    public static void Create()
    {
        string a = "Assets/_Project/";
        string[] inAssets = {
            "Art/Models", "Art/Textures/Planets", "Art/Textures/Sun",
            "Art/Textures/Marker", "Art/Textures/External",
            "Art/Materials", "Art/VFX", "Prefabs", "Scenes", "Scripts", "Data",
            "Audio/Narration", "Audio/Narration/External",
            "UI/Sprites", "UI/Fonts/External"
        };
        foreach (var f in inAssets) Directory.CreateDirectory(a + f);

        string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        foreach (var f in new[] { "Docs", "Blender_Source", "Marker_Cetak", "Builds" })
            Directory.CreateDirectory(Path.Combine(root, f));

        AssetDatabase.Refresh();
        Debug.Log("Folder proyek dibuat.");
    }
}
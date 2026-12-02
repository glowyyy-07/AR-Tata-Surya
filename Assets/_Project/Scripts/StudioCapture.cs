using System.IO;
using UnityEngine;

public class StudioCapture : MonoBehaviour
{
    [Header("Pengaturan Foto")]
    public string namaFile = "Merkurius";
    public int resolusi = 1024;

    [ContextMenu("Ambil Foto Sekarang")]
    void AmbilFotoTransparan()
    {
        Camera cam = GetComponent<Camera>();

        // Buat RenderTexture transparan (ARGB32)
        RenderTexture rt = new RenderTexture(resolusi, resolusi, 24, RenderTextureFormat.ARGB32);
        cam.targetTexture = rt;

        Texture2D hasil = new Texture2D(resolusi, resolusi, TextureFormat.ARGB32, false);
        cam.Render();

        RenderTexture.active = rt;
        hasil.ReadPixels(new Rect(0, 0, resolusi, resolusi), 0, 0);
        hasil.Apply();

        // Kembalikan kamera ke normal
        cam.targetTexture = null;
        RenderTexture.active = null;
        Destroy(rt);

        // Simpan ke folder Marker_Cetak/Raw_Renders di luar folder Assets
        string folderPath = Path.Combine(Application.dataPath, "../Marker_Cetak/Raw_Renders");
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        string filePath = Path.Combine(folderPath, namaFile + ".png");
        File.WriteAllBytes(filePath, hasil.EncodeToPNG());
        Debug.Log("Foto berhasil disimpan ke: " + filePath);
    }
}
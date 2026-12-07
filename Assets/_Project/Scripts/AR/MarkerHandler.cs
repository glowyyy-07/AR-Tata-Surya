using UnityEngine;

public class MarkerHandler : MonoBehaviour
{
    [Header("Referensi UI & Model")]
    public UIManager uiManager;
    public Transform modelPlanet;

    [Header("Data Planet")]
    public BodyData dataPlanet;

    [ContextMenu("Test: Marker Terdeteksi")]
    public void SaatMarkerTerdeteksi()
    {
        if (uiManager != null && dataPlanet != null)
        {
            uiManager.TampilkanInfoPlanet(
                dataPlanet.namaBenda,
                dataPlanet.deskripsiSingkat,
                dataPlanet.data1,
                dataPlanet.data2,
                dataPlanet.data3,
                dataPlanet.klipNarasi,
                modelPlanet
            );
        }
        else
        {
            Debug.LogWarning("UIManager atau DataPlanet belum diisi di Inspector!");
        }
    }

    [ContextMenu("Test: Marker Hilang")]
    public void SaatMarkerHilang()
    {
        if (uiManager != null)
        {
            uiManager.SembunyikanInfoPlanet(modelPlanet);
        }
    }
}
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Panel UI")]
    public GameObject panelScan;
    public GameObject panelDetected;

    [Header("Teks Dinamis")]
    public TextMeshProUGUI txtStatus;
    public TextMeshProUGUI txtNama;
    public TextMeshProUGUI txtDeskripsi;
    public TextMeshProUGUI txtData1;
    public TextMeshProUGUI txtData2;
    public TextMeshProUGUI txtData3;

    [Header("Audio Narasi")]
    public AudioSource audioSource;

    private AudioClip currentNarasi;
    private bool isPaused = false;
    private Transform currentPlanetModel;

    void Start()
    {
        SembunyikanInfoPlanet();
    }

    public void TampilkanInfoPlanet(string namaPlanet, string deskripsi, string diameter, string jarak, string satelit, AudioClip narasi, Transform planetModel)
    {
        panelScan.SetActive(false);
        panelDetected.SetActive(true);

        txtStatus.text = "Marker terdeteksi: " + namaPlanet;
        txtNama.text = namaPlanet;
        txtDeskripsi.text = deskripsi;
        txtData1.text = diameter;
        txtData2.text = jarak;
        txtData3.text = satelit;

        currentNarasi = narasi;
        currentPlanetModel = planetModel;
        isPaused = false;

        if (currentPlanetModel != null)
        {
            // Pastikan rotasi otomatis menyala saat marker baru terdeteksi
            Rotator[] rotators = currentPlanetModel.GetComponentsInChildren<Rotator>(true);
            foreach (Rotator r in rotators)
            {
                r.enabled = true;
            }

            // Pastikan mode geser mati saat marker baru terdeteksi
            TouchRotatePlanet[] touchRotators = currentPlanetModel.GetComponentsInChildren<TouchRotatePlanet>(true);
            foreach (TouchRotatePlanet t in touchRotators)
            {
                t.SetStatusJeda(false);
            }
        }

        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    public void SembunyikanInfoPlanet(Transform planetYangHilang = null)
    {
        // Cegah marker lama menutup panel jika kamera sudah pindah ke marker baru
        if (planetYangHilang != null && currentPlanetModel != planetYangHilang)
        {
            return;
        }

        panelScan.SetActive(true);
        panelDetected.SetActive(false);

        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
        currentPlanetModel = null;
    }

    public void ToggleNarasi()
    {
        if (audioSource == null || currentNarasi == null) return;

        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }
        else
        {
            audioSource.clip = currentNarasi;
            audioSource.Play();
        }
    }

    public void ToggleJedaRotasi()
    {
        isPaused = !isPaused;
        if (currentPlanetModel != null)
        {
            Rotator[] rotators = currentPlanetModel.GetComponentsInChildren<Rotator>(true);
            foreach (Rotator r in rotators)
            {
                r.enabled = !isPaused;
            }

            TouchRotatePlanet[] touchRotators = currentPlanetModel.GetComponentsInChildren<TouchRotatePlanet>(true);
            foreach (TouchRotatePlanet t in touchRotators)
            {
                t.SetStatusJeda(isPaused);
            }
        }
    }
}
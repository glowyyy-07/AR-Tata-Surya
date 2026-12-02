using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashManager : MonoBehaviour
{
    [Header("Pengaturan Splash")]
    [Tooltip("Lama waktu tampil sebelum pindah scene (detik)")]
    public float waktuTunggu = 3.0f;

    [Tooltip("Nama scene tujuan")]
    public string namaSceneTujuan = "01_MainMenu";

    void Start()
    {
        StartCoroutine(PindahKeMenuUtama());
    }

    IEnumerator PindahKeMenuUtama()
    {
        yield return new WaitForSeconds(waktuTunggu);
        SceneManager.LoadScene(namaSceneTujuan);
    }
}
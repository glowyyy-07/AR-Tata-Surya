using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Menyimpan nama scene terakhir secara otomatis
    private static string sceneSebelumnya = "01_MainMenu";

    public void PindahScene(string namaScene)
    {
        // Catat scene saat ini sebelum pindah
        sceneSebelumnya = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(namaScene);
    }

    public void KembaliKeSceneSebelumnya()
    {
        SceneManager.LoadScene(sceneSebelumnya);
    }

    public void KeluarAplikasi()
    {
        Application.Quit();
    }
}
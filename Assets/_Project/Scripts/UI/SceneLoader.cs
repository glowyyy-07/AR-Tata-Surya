using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void PindahScene(string namaScene)
    {
        SceneManager.LoadScene(namaScene);
    }

    public void KeluarAplikasi()
    {
        Application.Quit();
    }
}
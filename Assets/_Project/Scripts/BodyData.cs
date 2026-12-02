using UnityEngine;

[CreateAssetMenu(fileName = "BodyData_Baru", menuName = "AR Tata Surya/Body Data")]
public class BodyData : ScriptableObject
{
    [Header("Informasi Utama")]
    public string namaBenda;

    [TextArea(2, 3)]
    public string deskripsiSingkat; // Maksimal 1 baris sesuai rancangan

    [Header("3 Data Singkat")]
    public string data1; // Contoh: Diameter (12.742 km)
    public string data2; // Contoh: Jarak (149,6 juta km)
    public string data3; // Contoh: Satelit (1 satelit)

    [Header("Audio Narasi")]
    public AudioClip klipNarasi;
}
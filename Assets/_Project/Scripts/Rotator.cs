using UnityEngine;

public class Rotator : MonoBehaviour
{
    // Kecepatan putaran dalam derajat per detik (bisa diubah dari Inspector)
    public float kecepatanPutar = 10f;

    // Sumbu putaran, default sumbu Y
    public Vector3 sumbu = Vector3.up;

    void Update()
    {
        transform.Rotate(sumbu, kecepatanPutar * Time.deltaTime, Space.Self);
    }
}
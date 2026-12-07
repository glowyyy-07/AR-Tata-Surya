using UnityEngine;

public class TouchRotatePlanet : MonoBehaviour
{
    [Header("Pengaturan Geser")]
    public float kecepatanGeser = 0.3f;
    public float kecepatanKembali = 5f;

    [Header("Status Jeda")]
    public bool sedangDijeda = false;
    private bool perluResetKemiringan = false;

    void Update()
    {
        if (sedangDijeda)
        {
            // 1. Kontrol Sentuhan untuk HP (Android)
            if (Input.touchCount == 1)
            {
                Touch sentuhan = Input.GetTouch(0);
                if (sentuhan.phase == TouchPhase.Moved)
                {
                    PutarObjek(sentuhan.deltaPosition);
                }
            }
            // 2. Kontrol Mouse untuk Tes di Unity Editor
            else if (Input.GetMouseButton(0))
            {
                Vector2 delta = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 15f;
                PutarObjek(delta);
            }
        }
        else if (perluResetKemiringan)
        {
            // Kembalikan sumbu X dan Z ke 0 (kemiringan asli Tilt) tanpa mengganggu putaran Y
            Quaternion targetTegak = Quaternion.Euler(0, transform.localEulerAngles.y, 0);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, targetTegak, Time.deltaTime * kecepatanKembali);

            // Jika sudah kembali lurus, hentikan proses reset
            if (Quaternion.Angle(transform.localRotation, targetTegak) < 0.5f)
            {
                transform.localRotation = targetTegak;
                perluResetKemiringan = false;
            }
        }
    }

    void PutarObjek(Vector2 delta)
    {
        // Geser kanan-kiri (putar sumbu Y lokal)
        float rotasiY = -delta.x * kecepatanGeser;
        transform.Rotate(0, rotasiY, 0, Space.Self);

        // Geser atas-bawah (putar sumbu X dunia)
        float rotasiX = delta.y * kecepatanGeser;
        transform.Rotate(rotasiX, 0, 0, Space.World);
    }

    // Panggil fungsi ini dari tombol Jeda / Putar Anda
    public void SetStatusJeda(bool status)
    {
        sedangDijeda = status;
        if (!status)
        {
            // Saat tombol Putar ditekan lagi, aktifkan reset kemiringan
            perluResetKemiringan = true;
        }
    }
}
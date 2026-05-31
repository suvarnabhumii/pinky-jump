using UnityEngine;

public class MovingBlock : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Tentukan jarak gerak. X untuk Kiri/Kanan, Y untuk Atas/Bawah")]
    public Vector2 moveDistance;
    public float speed = 2f;

    private Vector3 startPosition;

    void Start()
    {
        // Menyimpan posisi awal blok agar tidak "hanyut"
        startPosition = transform.position;
    }

    void Update()
    {
        // Menggunakan fungsi PingPong untuk gerak bolak-balik otomatis
        float movement = Mathf.PingPong(Time.time * speed, 1);

        // Menghitung posisi baru berdasarkan jarak yang kita tentukan
        Vector3 targetPosition = new Vector3(
            startPosition.x + (moveDistance.x * movement),
            startPosition.y + (moveDistance.y * movement),
            startPosition.z
        );

        transform.position = targetPosition;
    }

    // --- FUNGSI AGAR PLAYER MENEMPEL ---

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Cek apakah objek yang menginjak blok memiliki Tag "Player"
        if (collision.gameObject.CompareTag("Player"))
        {
            // Jadikan Player sebagai 'anak' dari blok agar posisinya mengikuti
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        // Saat Player melompat atau keluar dari blok
        if (collision.gameObject.CompareTag("Player"))
        {
            // Lepaskan Player dari blok (tidak jadi anak lagi)
            collision.transform.SetParent(null);
        }
    }
}
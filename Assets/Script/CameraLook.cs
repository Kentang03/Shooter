using UnityEngine;

public class CameraLook : MonoBehaviour
{
    [Header("Mouse Settings")]
    public float mouseSensitivity = 100f;

    [Header("Object References")]
    public Transform playerBody;

    private float xRotation = 0f;

    void Start()
    {
        // Mengunci kursor di tengah layar dan menyembunyikannya
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // Mengambil input dari gerakan mouse
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // --- Rotasi Vertikal (Lihat Atas/Bawah) ---
        // Mengurangi rotasi x dengan input mouse Y
        // Dibalik (-) karena gerakan mouse ke atas seharusnya membuat kamera melihat ke atas
        xRotation -= mouseY;

        // Membatasi rotasi vertikal agar kamera tidak berputar terbalik
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Menerapkan rotasi HANYA pada kamera (secara lokal)
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // --- Rotasi Horizontal (Lihat Kiri/Kanan) ---
        // Memutar seluruh badan karakter (playerBody) berdasarkan gerakan mouse X
        playerBody.Rotate(Vector3.up * mouseX);
    }
}
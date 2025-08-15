using Photon.Pun;
using UnityEngine;

public class PlayerShooting : MonoBehaviourPun
{
    public Transform firePoint;         // Titik keluarnya peluru
    public GameObject bulletPrefab;     // Prefab peluru
    public GameObject bulletSmokeEffect;

    void Update()
    {
        if (!photonView.IsMine) return; // Hanya player lokal yang bisa menembak

        if (Input.GetButtonDown("Fire1")) // Default mouse kiri
        {
            Shoot();
        }
    }

    void Shoot()
    {
        PhotonNetwork.Instantiate(bulletPrefab.name, firePoint.position, firePoint.rotation);
        PhotonNetwork.Instantiate(bulletSmokeEffect.name, firePoint.position, firePoint.rotation);
    }
}

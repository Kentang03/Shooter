// PlayerSetup.cs
using Photon.Pun;
using UnityEngine;

public class PlayerSetup : MonoBehaviourPun
{
    public GameObject camera;

    public PlayerMovement playerMovement;

    void Start()
    {
        if (!photonView.IsMine)
        {
            gameObject.tag = "Enemy"; // Penting agar bullet bisa deteksi lawan
        }
    }

    public void LocalPlayer()
    {
        playerMovement.enabled = true;
        camera.SetActive(true);
    }
}

using Photon.Pun;
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviourPun
{
    public int maxHealth = 100;
    public int currentHealth;

    public Transform spawnPoint;
    public GameObject playerCamera;

    private CharacterController characterController;

    [Header("Health UI")]
    public GameObject healthBarUIPrefab;
    private HealthBar healthBarInstance;

    private void Start()
    {
        currentHealth = maxHealth;
        characterController = GetComponent<CharacterController>();

        if (photonView.IsMine)
        {
            GameObject canvas = GameObject.Find("Canvas");
            healthBarInstance = healthBarUIPrefab.GetComponent<HealthBar>();
            healthBarInstance.SetMaxHealth(maxHealth);
        }
    }

    [PunRPC]
    public void TakeDamage(int amount)
    {
        if (!photonView.IsMine) return;

        if (currentHealth <= 0) return; // Sudah mati, abaikan damage berikutnya

        currentHealth -= amount;

        if (healthBarInstance != null)
            healthBarInstance.SetHealth(currentHealth);

        if (currentHealth <= 0)
        {
            StartCoroutine(DieAndRespawn());
        }
    }

    IEnumerator DieAndRespawn()
    {
        if (playerCamera != null)
        {
            playerCamera.transform.SetParent(null);
            Rigidbody rb = playerCamera.AddComponent<Rigidbody>();
            rb.mass = 1;
        }

        if (characterController != null)
            characterController.enabled = false;

        yield return new WaitForSeconds(3f);

        transform.position = spawnPoint.position;
        transform.rotation = spawnPoint.rotation;

        currentHealth = maxHealth;

        if (healthBarInstance != null)
            healthBarInstance.SetHealth(currentHealth);

        if (playerCamera != null)
        {
            Destroy(playerCamera.GetComponent<Rigidbody>());
            playerCamera.transform.SetParent(transform);
            playerCamera.transform.localPosition = new Vector3(-0.02f, 0.7299999f, 0f);
            playerCamera.transform.localRotation = Quaternion.identity;
        }

        if (characterController != null)
            characterController.enabled = true;
    }
}

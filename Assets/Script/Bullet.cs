using Photon.Pun;
using UnityEngine;

public class Bullet : MonoBehaviourPun
{
    public float speed = 10f;
    public float lifeTime = 3f;
    public GameObject explosionEffect;
    public int damage = 20;

    void Start()
    {
        GetComponent<Rigidbody>().linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        GameObject target = collision.gameObject;

        // Efek jika mengenai lingkungan
        if (target.CompareTag("Environment"))
        {
            PhotonNetwork.Instantiate(explosionEffect.name, transform.position, transform.rotation);
            Destroy(gameObject);
        }

        // Jika mengenai player lawan (dengan tag "Enemy")
        if (target.CompareTag("Enemy"))
        {
            // Berikan damage hanya ke lawan melalui RPC
            PhotonView targetPhotonView = target.GetComponent<PhotonView>();
            if (targetPhotonView != null && targetPhotonView.Owner != null)
            {
                Debug.Log("Hit enemy: " + target.name);
                targetPhotonView.RPC("TakeDamage", targetPhotonView.Owner, damage);
            }

            PhotonNetwork.Instantiate(explosionEffect.name, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }
}

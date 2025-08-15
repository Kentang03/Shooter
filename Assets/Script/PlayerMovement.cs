using Photon.Pun;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    public float sprintSpeed = 10f;

    [Header("Ground Check")]
    public float groundCheckDistance = 0.2f;
    public LayerMask groundLayer;

    [Header("Recall Effect")]
    public GameObject recallEffect;
    public Transform recallSpawnPosition;

    private Rigidbody rb;
    private bool isGrounded;
    public bool isSprinting = false;
    private Vector3 inputDirection;

    private GameObject currentRecallEffect; // Efek recall yang aktif saat ini

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Debug.Log(Physics.gravity);
    }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        inputDirection = new Vector3(horizontal, 0f, vertical).normalized;

        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance + 0.1f, groundLayer);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }

        isSprinting = Input.GetKey(KeyCode.LeftShift);

        // Tombol E untuk recall
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryStartRecall();
        }

        // Auto-cancel recall jika bergerak
        if (currentRecallEffect != null && inputDirection.magnitude > 0.01f)
        {
            CancelRecall();
        }
    }

    void FixedUpdate()
    {
        Vector3 move = transform.TransformDirection(inputDirection) * (isSprinting ? sprintSpeed : moveSpeed);
        Vector3 velocity = rb.linearVelocity;
        velocity.x = move.x;
        velocity.z = move.z;
        rb.linearVelocity = velocity;
    }

    void Jump()
    {
        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;
        rb.linearVelocity = velocity;

        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    void TryStartRecall()
    {
        if (inputDirection.magnitude > 0.01f)
        {
            Debug.Log("Tidak bisa recall saat bergerak!");
            return;
        }

        if (currentRecallEffect != null)
        {
            Destroy(currentRecallEffect);
        }

        currentRecallEffect = PhotonNetwork.Instantiate(recallEffect.name, recallSpawnPosition.position, Quaternion.identity);
        currentRecallEffect.transform.SetParent(transform);
    }

    void CancelRecall()
    {
        if (currentRecallEffect != null)
        {
            Destroy(currentRecallEffect);
            currentRecallEffect = null;
            Debug.Log("Recall dibatalkan karena bergerak.");
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * (groundCheckDistance + 0.1f));
    }
}

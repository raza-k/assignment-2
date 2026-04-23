using UnityEngine;

public class MarbleController : MonoBehaviour
{
    [SerializeField] private float moveForce = 10f;

    private Rigidbody rb;
    private float moveX;
    private float moveZ;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        moveX = Input.GetAxis("Horizontal");
        moveZ = Input.GetAxis("Vertical");
    }

    void FixedUpdate()
    {
        Vector3 force = new Vector3(moveX, 0f, moveZ) * moveForce;
        rb.AddForce(force);
    }
}
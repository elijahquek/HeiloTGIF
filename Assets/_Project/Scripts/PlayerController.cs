using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float grabRadius = 2f;
    [SerializeField] private KeyCode grabKey = KeyCode.Space;
    private CircleCollider2D grabArea;

    private void Start()
    {
        // Create grab area
        grabArea = gameObject.AddComponent<CircleCollider2D>();
        grabArea.radius = grabRadius;
        grabArea.isTrigger = true;

        // Add rigidbody for physics
        Rigidbody2D rb = gameObject.AddComponent<Rigidbody2D>();
        rb.isKinematic = true;
    }

    private void Update()
    {
        if (!GameManager.Instance.IsGameActive) return;

        // Handle movement
        HandleMovement();

        // Handle grabbing
        if (Input.GetKeyDown(grabKey))
        {
            GrabItem();
        }

        // Handle help request
        if (Input.GetKeyDown(KeyCode.H))
        {
            GameManager.Instance.PlayerStuck();
        }
    }

    private void HandleMovement()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveY = Input.GetAxis("Vertical");

        Vector3 newPos = transform.position + new Vector3(moveX, moveY, 0) * Time.deltaTime * 5f;
        transform.position = newPos;
    }

    private void GrabItem()
    {
        // Find all colliders in grab radius
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, grabRadius);

        foreach (Collider2D collider in colliders)
        {
            ConveyorItem item = collider.GetComponent<ConveyorItem>();
            if (item != null)
            {
                item.Collect();
                Debug.Log($"Grabbed: {item.GetIngredient().name}");
                break; // Only grab one item at a time
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, grabRadius);
    }
}

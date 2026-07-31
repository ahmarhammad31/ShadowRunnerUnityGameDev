using UnityEngine;

public class DualGroundMover : MonoBehaviour
{
    [Header("Ground References")]
    public GameObject ground1;
    public GameObject ground2;

    [Header("Settings")]
    public float groundLength = 100f;  // Ground ka Z length (Scale Z × 10 = 10 × 10 = 100)

    [Header("Player Reference")]
    public Transform player;

    [Header("Debug")]
    public bool showDebugInfo = true;

    void Start()
    {
        if (ground1 == null || ground2 == null)
        {
         //   Debug.LogError("Ground references missing! Assign both grounds in Inspector.");
            return;
        }

        if (player == null)
        {
            Debug.LogError("Player reference missing! Assign Player in Inspector.");
            return;
        }

        // Initial positions
        ground1.transform.position = new Vector3(0, 0, 0);
        ground2.transform.position = new Vector3(0, 0, groundLength);

        if (showDebugInfo)
        {
            Debug.Log("=== Dual Ground System Initialized ===");
            Debug.Log("Ground 1 at Z: " + ground1.transform.position.z);
            Debug.Log("Ground 2 at Z: " + ground2.transform.position.z);
            Debug.Log("Ground Length: " + groundLength);
        }
    }

    void Update()
    {
        if (GameManager.Instance == null) return;
        if (!GameManager.Instance.isGameStarted || GameManager.Instance.isGameOver)
            return;

        if (ground1 == null || ground2 == null || player == null)
            return;

        float speed = GameManager.Instance.currentSpeed;

        // Move both grounds backward
        ground1.transform.position += Vector3.back * speed * Time.deltaTime;
        ground2.transform.position += Vector3.back * speed * Time.deltaTime;

        // Check Ground 1 - Agar player ke peeche chala gaya
        if (ground1.transform.position.z < player.position.z - groundLength)
        {
            // Reset ahead of Ground 2
            float newZ = ground2.transform.position.z + groundLength;
            ground1.transform.position = new Vector3(0, 0, newZ);

            if (showDebugInfo)
                Debug.Log("Ground 1 recycled to Z: " + newZ);
        }

        // Check Ground 2 - Agar player ke peeche chala gaya
        if (ground2.transform.position.z < player.position.z - groundLength)
        {
            // Reset ahead of Ground 1
            float newZ = ground1.transform.position.z + groundLength;
            ground2.transform.position = new Vector3(0, 0, newZ);

            if (showDebugInfo)
                Debug.Log("Ground 2 recycled to Z: " + newZ);
        }
    }

    // Visual debug in Scene view
    void OnDrawGizmos()
    {
        if (player == null || ground1 == null || ground2 == null) return;

        // Ground 1 boundary (cyan)
        Gizmos.color = Color.cyan;
        Vector3 g1Start = ground1.transform.position;
        Vector3 g1End = g1Start + Vector3.forward * groundLength;
        Gizmos.DrawLine(g1Start + Vector3.left * 5, g1Start + Vector3.right * 5);
        Gizmos.DrawLine(g1End + Vector3.left * 5, g1End + Vector3.right * 5);

        // Ground 2 boundary (cyan)
        Vector3 g2Start = ground2.transform.position;
        Vector3 g2End = g2Start + Vector3.forward * groundLength;
        Gizmos.DrawLine(g2Start + Vector3.left * 5, g2Start + Vector3.right * 5);
        Gizmos.DrawLine(g2End + Vector3.left * 5, g2End + Vector3.right * 5);

        // Reset line (red) - jaha grounds recycle hoti hain
        Gizmos.color = Color.red;
        float resetZ = player.position.z - groundLength;
        Vector3 resetLine = new Vector3(0, 0.5f, resetZ);
        Gizmos.DrawLine(resetLine + Vector3.left * 10, resetLine + Vector3.right * 10);
    }
}
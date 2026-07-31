using UnityEngine;

public class Coins : MonoBehaviour
{
    [Header("Coin Settings")]
    public float rotationSpeed = 200f;
    public float destroyPosition = -15f; // Player se kitna piche ja kar delete ho

    void Update()
    {
        // Check karein ke game chal rahi hai ya nahi
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.isGameOver || !GameManager.Instance.isGameStarted)
            return;

        // ROTATION FIX:
        // Kyunke Cylinder 90 degree rotated hai (khara karne ke liye), 
        // toh hum Vector3.forward axis par rotate karenge taake wo pahiye ki tarah ghume.
        transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);

        // MOVEMENT:
        // Coin ko piche ki taraf move karna (Game speed ke mutabiq)
        transform.position += Vector3.back * GameManager.Instance.currentSpeed * Time.deltaTime;

        // DESTROY:
        // Agar coin player se kafi piche nikal jaye toh delete kar do
        if (transform.position.z <= destroyPosition)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Player ya Shadow se takrane par collect ho
        if (other.CompareTag("Player") || other.CompareTag("Shadow"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.CollectCoin();
            }

            // Collect hone par delete kar do
            Destroy(gameObject);
        }
    }
}
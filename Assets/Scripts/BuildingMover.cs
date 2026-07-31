using UnityEngine;

public class BuildingMover : MonoBehaviour
{
    public float destroyDistance = -50f;

    void Update()
    {
        if (GameManager.Instance == null) return;
        if (!GameManager.Instance.isGameStarted || GameManager.Instance.isGameOver)
            return;

        // Move backward with game speed
        transform.position += Vector3.back * GameManager.Instance.currentSpeed * Time.deltaTime;

        // Destroy when behind player
        if (transform.position.z < destroyDistance)
        {
            Destroy(gameObject);
        }
    }
}
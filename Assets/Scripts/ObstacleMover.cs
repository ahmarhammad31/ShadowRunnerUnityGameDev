// ============================================
// SCRIPT 7: ObstacleMover.cs
// ============================================
using UnityEngine;

public class ObstacleMover : MonoBehaviour
{
    [Header("Movement Settings")]
    public float destroyPosition = -10f;
    
    void Update()
    {
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.isGameOver || !GameManager.Instance.isGameStarted)
            return;
        
        transform.position += Vector3.back * GameManager.Instance.currentSpeed * Time.deltaTime;
        
        if (transform.position.z <= destroyPosition)
        {
            Destroy(gameObject);
        }
    }
}
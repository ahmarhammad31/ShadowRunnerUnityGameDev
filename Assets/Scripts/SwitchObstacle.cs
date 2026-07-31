// SCRIPT 9: SwitchObstacle.cs
// ============================================
using UnityEngine;

public class SwitchObstacle : MonoBehaviour
{
    [Header("Switch Settings")]
    public GameObject linkedObstacle;
    public bool isActivated = false;
    
    public void Activate()
    {
        if (isActivated) return;
        
        isActivated = true;
        
        if (linkedObstacle != null)
        {
            Collider obstacleCollider = linkedObstacle.GetComponent<Collider>();
            if (obstacleCollider != null)
            {
                obstacleCollider.enabled = false;
            }
            
            Destroy(linkedObstacle, 0.5f);
        }
        
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddBonusPoints(GameManager.Instance.perfectObstacleBonus, "Switch!");
        }
    }
}
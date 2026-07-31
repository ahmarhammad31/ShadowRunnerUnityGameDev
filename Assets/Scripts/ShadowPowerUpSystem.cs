using UnityEngine;
using TMPro;

public class ShadowPowerUpSystem : MonoBehaviour
{
    [Header("Character References")]
    public GameObject player;
    public GameObject shadow;

    [Header("Shadow Power Settings")]
    public float shadowDuration = 5f;           // Shadow mode lasts 5 seconds
    public float shadowCooldown = 10f;          // 10 second cooldown
    public bool requiresOrbs = false;           // Need to collect orbs to activate?
    public int orbsRequired = 3;                // How many orbs needed

    [Header("Current State")]
    private bool isShadowMode = false;
    private float shadowTimer = 0f;
    private float cooldownTimer = 0f;
    private int orbsCollected = 0;

    [Header("UI References")]
    public TextMeshProUGUI shadowMeterText;     // Shows: "Shadow: Ready" or "5.2s"
    public TextMeshProUGUI cooldownText;        // Shows: "Cooldown: 8s"
    public TextMeshProUGUI orbsText;            // Shows: "Orbs: 2/3"

    void Start()
    {
        // Start with Player visible
        if (player) player.SetActive(true);
        if (shadow) shadow.SetActive(false);

        UpdateUI();
    }

    void Update()
    {
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.isGameOver || !GameManager.Instance.isGameStarted)
            return;

        // Handle shadow mode timer
        if (isShadowMode)
        {
            shadowTimer -= Time.deltaTime;

            if (shadowTimer <= 0)
            {
                DeactivateShadowMode();
            }
        }

        // Handle cooldown
        if (cooldownTimer > 0)
        {
            cooldownTimer -= Time.deltaTime;
        }

        // Check for switch input
        if (MobileInputManager.Instance != null && MobileInputManager.Instance.GetSwitchInput())
        {
            TryActivateShadowMode();
        }

        UpdateUI();
    }

    public void TryActivateShadowMode()
    {
        // Already in shadow mode?
        if (isShadowMode) return;

        // On cooldown?
        if (cooldownTimer > 0)
        {
            if (shadowMeterText)
                shadowMeterText.text = "Cooldown!";
            return;
        }

        // Need orbs?
        if (requiresOrbs && orbsCollected < orbsRequired)
        {
            if (shadowMeterText)
                shadowMeterText.text = "Need Orbs!";
            return;
        }

        // Activate!
        ActivateShadowMode();
    }

    void ActivateShadowMode()
    {
        isShadowMode = true;
        shadowTimer = shadowDuration;

        // Use orbs if required
        if (requiresOrbs)
        {
            orbsCollected = 0;
        }

        // Copy position and switch
        if (player && shadow)
        {
            shadow.transform.position = player.transform.position;
            player.SetActive(false);
            shadow.SetActive(true);
        }

        // Update controllers
        UpdateControllers();

        // Bonus points
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddBonusPoints(50, "Shadow Mode!");
            GameManager.Instance.UpdateCharacterDisplay("SHADOW MODE");
        }

        Debug.Log("Shadow Mode Activated!");
    }

    void DeactivateShadowMode()
    {
        isShadowMode = false;
        cooldownTimer = shadowCooldown;

        // Switch back to player
        if (player && shadow)
        {
            player.transform.position = shadow.transform.position;
            shadow.SetActive(false);
            player.SetActive(true);
        }

        // Update controllers
        UpdateControllers();

        // Update UI
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateCharacterDisplay("PLAYER");
        }

        Debug.Log("Shadow Mode Ended!");
    }

    void UpdateControllers()
    {
        if (player)
        {
            PlayerController playerCtrl = player.GetComponent<PlayerController>();
            if (playerCtrl) playerCtrl.isActiveCharacter = !isShadowMode;
        }

        if (shadow)
        {
            ShadowController shadowCtrl = shadow.GetComponent<ShadowController>();
            if (shadowCtrl) shadowCtrl.isActiveCharacter = isShadowMode;
        }
    }

    void UpdateUI()
    {
        // Shadow meter/timer
        if (shadowMeterText)
        {
            if (isShadowMode)
            {
                shadowMeterText.text = "Shadow: " + shadowTimer.ToString("F1") + "s";
            }
            else if (cooldownTimer > 0)
            {
                shadowMeterText.text = "Cooldown: " + Mathf.CeilToInt(cooldownTimer) + "s";
            }
            else
            {
                shadowMeterText.text = "Shadow: READY!";
            }
        }

        // Orbs collected
        if (orbsText && requiresOrbs)
        {
            orbsText.text = "Orbs: " + orbsCollected + "/" + orbsRequired;
            orbsText.gameObject.SetActive(true);
        }
        else if (orbsText)
        {
            orbsText.gameObject.SetActive(false);
        }
    }

    // Call this when player collects shadow orb
    public void CollectShadowOrb()
    {
        if (!requiresOrbs) return;

        orbsCollected++;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddBonusPoints(10, "Orb!");
        }

        Debug.Log("Shadow Orb collected! Total: " + orbsCollected);
    }

    // Public getter
    public bool IsShadowMode()
    {
        return isShadowMode;
    }
}
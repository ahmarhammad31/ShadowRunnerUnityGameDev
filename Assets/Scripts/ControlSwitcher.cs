using UnityEngine;

public class ControlSwitcher : MonoBehaviour
{
    [Header("Character References")]
    public GameObject player;
    public GameObject shadow;

    [Header("Switch Settings")]
    public float switchCooldown = 0.3f;
    private float lastSwitchTime = 0f;
    private bool isControllingPlayer = true;

    void Start()
    {
        // Initially show only Player, hide Shadow
        UpdateCharacterVisibility();
        UpdateControlState();
    }

    void Update()
    {
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.isGameOver || !GameManager.Instance.isGameStarted)
            return;

        bool switchPressed = false;

        if (MobileInputManager.Instance != null)
        {
            switchPressed = MobileInputManager.Instance.GetSwitchInput();
        }

        if (switchPressed && Time.time >= lastSwitchTime + switchCooldown)
        {
            SwitchControl();
        }
    }

    void SwitchControl()
    {
        // Get old character's position before switching
        GameObject oldCharacter = isControllingPlayer ? player : shadow;
        GameObject newCharacter = isControllingPlayer ? shadow : player;

        // Toggle control
        isControllingPlayer = !isControllingPlayer;
        lastSwitchTime = Time.time;

        // Copy position from old to new character
        if (oldCharacter != null && newCharacter != null)
        {
            newCharacter.transform.position = oldCharacter.transform.position;
        }

        // Update who's active and visible
        UpdateControlState();
        UpdateCharacterVisibility();

        // Award bonus points
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddBonusPoints(GameManager.Instance.switchBonus, "Switch!");

            string characterName = isControllingPlayer ? "PLAYER" : "SHADOW";
            GameManager.Instance.UpdateCharacterDisplay(characterName);
        }



        // ADD THIS:
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySwitchSound();
        }
    }

    void UpdateControlState()
    {
        // Update Player controller
        if (player != null)
        {
            PlayerController playerCtrl = player.GetComponent<PlayerController>();
            if (playerCtrl != null)
            {
                playerCtrl.isActiveCharacter = isControllingPlayer;
            }
        }

        // Update Shadow controller
        if (shadow != null)
        {
            ShadowController shadowCtrl = shadow.GetComponent<ShadowController>();
            if (shadowCtrl != null)
            {
                shadowCtrl.isActiveCharacter = !isControllingPlayer;
            }
        }
    }

    void UpdateCharacterVisibility()
    {
        // Show/Hide Player
        if (player != null)
        {
            player.SetActive(isControllingPlayer);
        }

        // Show/Hide Shadow
        if (shadow != null)
        {
            shadow.SetActive(!isControllingPlayer);
        }
    }

    public bool IsControllingPlayer()
    {
        return isControllingPlayer;
    }
}
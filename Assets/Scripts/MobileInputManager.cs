using UnityEngine;

public class MobileInputManager : MonoBehaviour
{
    public static MobileInputManager Instance;

    [Header("Swipe Detection")]
    public float minSwipeDistance = 50f;
    public float maxSwipeTime = 0.5f;

    private Vector2 swipeStartPos;
    private float swipeStartTime;
    private bool isSwiping = false;

    [Header("Input States")]
    private bool leftInput = false;
    private bool rightInput = false;
    private bool jumpInput = false;
    private bool slideInput = false;
    private bool switchInput = false;

  //  [Header("Control Mode")]
    public enum ControlMode { Buttons, Swipe, Hybrid }
    public ControlMode controlMode = ControlMode.Hybrid;

    public bool showDebugLogs = true;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Update()
    {
        leftInput = false;
        rightInput = false;
        jumpInput = false;
        slideInput = false;
        switchInput = false;

        if (controlMode == ControlMode.Swipe || controlMode == ControlMode.Hybrid)
        {
            DetectSwipes();
        }
    }

    void DetectSwipes()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                swipeStartPos = touch.position;
                swipeStartTime = Time.time;
                isSwiping = true;

                if (showDebugLogs)
                    Debug.Log("Touch started at: " + swipeStartPos);
            }
            else if (touch.phase == TouchPhase.Ended && isSwiping)
            {
                ProcessSwipe(touch.position);
                isSwiping = false;
            }
        }

#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            swipeStartPos = Input.mousePosition;
            swipeStartTime = Time.time;
            isSwiping = true;
            
            if (showDebugLogs)
                Debug.Log("Mouse click started at: " + swipeStartPos);
        }
        else if (Input.GetMouseButtonUp(0) && isSwiping)
        {
            ProcessSwipe(Input.mousePosition);
            isSwiping = false;
        }
#endif
    }

    void ProcessSwipe(Vector2 endPos)
    {
        Vector2 swipeEndPos = endPos;
        float swipeTime = Time.time - swipeStartTime;

        if (showDebugLogs)
            Debug.Log("Swipe ended. Time: " + swipeTime);

        if (swipeTime <= maxSwipeTime)
        {
            Vector2 swipeDelta = swipeEndPos - swipeStartPos;

            if (showDebugLogs)
                Debug.Log("Swipe distance: " + swipeDelta.magnitude);

            if (swipeDelta.magnitude >= minSwipeDistance)
            {
                float x = swipeDelta.x;
                float y = swipeDelta.y;

                if (Mathf.Abs(x) > Mathf.Abs(y))
                {
                    if (x > 0)
                    {
                        rightInput = true;
                        if (showDebugLogs)
                            Debug.Log("RIGHT SWIPE");
                    }
                    else
                    {
                        leftInput = true;
                        if (showDebugLogs)
                            Debug.Log("LEFT SWIPE");
                    }
                }
                else
                {
                    if (y > 0)
                    {
                        jumpInput = true;
                        if (showDebugLogs)
                            Debug.Log("JUMP SWIPE");
                    }
                    else
                    {
                        slideInput = true;
                        if (showDebugLogs)
                            Debug.Log("SLIDE SWIPE");
                    }
                }
            }
            else
            {
                if (showDebugLogs)
                    Debug.Log("Swipe too short");
            }
        }
    }

    public bool GetLeftInput() { return leftInput; }
    public bool GetRightInput() { return rightInput; }
    public bool GetJumpInput() { return jumpInput; }
    public bool GetSlideInput() { return slideInput; }
    public bool GetSwitchInput() { return switchInput; }

    public void OnLeftButton()
    {
        leftInput = true;
        if (showDebugLogs)
            Debug.Log("LEFT BUTTON");
    }

    public void OnRightButton()
    {
        rightInput = true;
        if (showDebugLogs)
            Debug.Log("RIGHT BUTTON");
    }

    public void OnJumpButton()
    {
        jumpInput = true;
        if (showDebugLogs)
            Debug.Log("JUMP BUTTON");
    }

    public void OnSlideButton()
    {
        slideInput = true;
        if (showDebugLogs)
            Debug.Log("SLIDE BUTTON");
    }

    public void OnSwitchButton()
    {
        switchInput = true;
        if (showDebugLogs)
            Debug.Log("SWITCH BUTTON");
    }
}
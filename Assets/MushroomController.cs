
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

public class MushroomController : MonoBehaviour
{
    [Header("Mushroom")]
    public SkinnedMeshRenderer face;

    public string surprisedShape = "Surprised";
    public string winkShape = "Wink";

    [Header("Animation")]
    public float transitionDuration = 1f;
    public string walkingStateName = "Walk";

    private Animator animator;

    private Vector3 originalPosition;
    private Quaternion originalRotation;

    private int surprisedIndex;
    private int winkIndex;

    private float surprisedWeight = 0f;
    private float winkWeight = 0f;

    // Facial animation targets
    private float surprisedTarget = 0f;
    private float winkTarget = 0f;

    private bool surprisedPlaying = false;
    private bool winkPlaying = false;

    private bool surprisedTurningOn = false;
    private bool winkTurningOn = false;

    // XR controllers
    private UnityEngine.XR.InputDevice rightController;
    private UnityEngine.XR.InputDevice leftController;

    private bool rightAWasPressed = false;
    private bool rightBWasPressed = false;
    private bool leftXWasPressed = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        if (face == null || face.sharedMesh == null)
        {
            Debug.LogError("Face renderer or mesh is missing!");
            enabled = false;
            return;
        }

        surprisedIndex =
            face.sharedMesh.GetBlendShapeIndex(surprisedShape);

        winkIndex =
            face.sharedMesh.GetBlendShapeIndex(winkShape);

        if (surprisedIndex < 0 || winkIndex < 0)
        {
            Debug.LogError("Could not find facial Blend Shapes!");
            enabled = false;
            return;
        }

        if (animator == null)
        {
            Debug.LogError("Animator not found!");
            enabled = false;
            return;
        }

        animator.speed = 0f;

        ResetAllFaces();
        FindControllers();

        originalPosition = transform.position;
        originalRotation = transform.rotation;
    }

    void FindControllers()
    {
        rightController =
            InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        leftController =
            InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
    }

    void Update()
    {
        if (!rightController.isValid || !leftController.isValid)
        {
            FindControllers();
        }

        // KEYBOARD CONTROLS
        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame ||
                Keyboard.current.numpad1Key.wasPressedThisFrame)
                PlaySurprised();

            if (Keyboard.current.digit2Key.wasPressedThisFrame ||
                Keyboard.current.numpad2Key.wasPressedThisFrame)
                PlayWink();

            if (Keyboard.current.digit3Key.wasPressedThisFrame ||
                Keyboard.current.numpad3Key.wasPressedThisFrame)
                ToggleWalk();
        }

        // META QUEST CONTROLLERS
        bool aPressed = false;
        bool bPressed = false;
        bool xPressed = false;

        if (rightController.isValid)
        {
            rightController.TryGetFeatureValue(
                UnityEngine.XR.CommonUsages.primaryButton,
                out aPressed);

            rightController.TryGetFeatureValue(
                UnityEngine.XR.CommonUsages.secondaryButton,
                out bPressed);
        }

        if (leftController.isValid)
        {
            leftController.TryGetFeatureValue(
                UnityEngine.XR.CommonUsages.primaryButton,
                out xPressed);
        }

        if (aPressed && !rightAWasPressed)
            PlaySurprised();

        if (bPressed && !rightBWasPressed)
            PlayWink();

        if (xPressed && !leftXWasPressed)
            ToggleWalk();

        rightAWasPressed = aPressed;
        rightBWasPressed = bPressed;
        leftXWasPressed = xPressed;

        // FACIAL ANIMATION
        float speed =
            100f / Mathf.Max(transitionDuration, 0.01f);

        float step = speed * Time.deltaTime;

        // Surprised animation
        if (surprisedPlaying)
        {
            surprisedWeight = Mathf.MoveTowards(
                surprisedWeight,
                surprisedTarget,
                step
            );

            if (Mathf.Approximately(
                surprisedWeight, surprisedTarget))
            {
                if (surprisedTurningOn)
                {
                    // Start turning OFF
                    surprisedTurningOn = false;
                    surprisedTarget = 0f;
                }
                else
                {
                    // Animation finished
                    surprisedPlaying = false;
                }
            }
        }

        // Wink animation
        if (winkPlaying)
        {
            winkWeight = Mathf.MoveTowards(
                winkWeight,
                winkTarget,
                step
            );

            if (Mathf.Approximately(
                winkWeight, winkTarget))
            {
                if (winkTurningOn)
                {
                    // Start turning OFF
                    winkTurningOn = false;
                    winkTarget = 0f;
                }
                else
                {
                    // Animation finished
                    winkPlaying = false;
                }
            }
        }
    }

    void LateUpdate()
    {
        if (face == null || face.sharedMesh == null)
            return;

        ResetAllFaces();

        face.SetBlendShapeWeight(
            surprisedIndex, surprisedWeight);

        face.SetBlendShapeWeight(
            winkIndex, winkWeight);
    }

    void PlaySurprised()
    {
        // Cancel previous expression
        winkPlaying = false;
        winkWeight = 0f;
        winkTarget = 0f;

        // Restart surprised expression
        surprisedWeight = 0f;
        surprisedTarget = 100f;

        surprisedTurningOn = true;
        surprisedPlaying = true;
    }

    void PlayWink()
    {
        // Cancel previous expression
        surprisedPlaying = false;
        surprisedWeight = 0f;
        surprisedTarget = 0f;

        // Restart wink expression
        winkWeight = 0f;
        winkTarget = 100f;

        winkTurningOn = true;
        winkPlaying = true;
    }

    void ToggleWalk()
    {
        // Reset mushroom to original position and rotation
        transform.position = originalPosition;
        transform.rotation = originalRotation;

        // Reset facial expressions
        surprisedPlaying = false;
        winkPlaying = false;

        surprisedWeight = 0f;
        winkWeight = 0f;

        surprisedTarget = 0f;
        winkTarget = 0f;

        ResetAllFaces();

        // Restart walking animation from the beginning
        animator.speed = 0f;

        animator.Rebind();
        animator.Update(0f);

        animator.Play(walkingStateName, 0, 0f);
        animator.Update(0f);

        // Resume playback
        animator.speed = 1f;
    }

    void ResetAllFaces()
    {
        if (face == null || face.sharedMesh == null)
            return;

        for (int i = 0; i < face.sharedMesh.blendShapeCount; i++)
        {
            face.SetBlendShapeWeight(i, 0f);
        }
    }
}

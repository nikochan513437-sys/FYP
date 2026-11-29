using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRSimpleInteractable))]
public class JoyStick : MonoBehaviour
{
    public enum JoystickDir
    {
        Center,
        Back,
        Left,
        Right
    }

    [Header("预设角度（Local Euler Angles）")]
    public Vector3 centerEuler;
    public Vector3 backEuler;
    public Vector3 leftEuler;
    public Vector3 rightEuler;

    [Header("触发阈值与平滑")]
    public float moveThreshold = 0.025f;
    public bool smoothMove = true;
    public float smoothSpeed = 18f;

    [Header("调试查看")]
    public JoystickDir currentDir = JoystickDir.Center;
    public bool isActive = false;
    public Vector3 debugLocalDelta;

    private XRSimpleInteractable _interactable;
    private Transform _handTransform;
    private Vector3 _grabStartHandPos;
    private Vector3 _lockedRight;
    private Vector3 _lockedForward;

    private void Awake()
    {
        _interactable = GetComponent<XRSimpleInteractable>();
    }

    private void Reset()
    {
        centerEuler = transform.localEulerAngles;
    }

    public void OnStartControl(BaseInteractionEventArgs args)
    {
        if (args.interactorObject != null)
        {
            StartControlWithHand(args.interactorObject.transform);
        }
    }

    public void OnStopControl(BaseInteractionEventArgs args)
    {
        StopControl();
    }

    // 无参接口：可在 Inspector 的 Hover Entered / Select Entered 中直接绑定
    public void ActivateJoystick()
    {
        Transform foundHand = null;

        if (_interactable != null)
        {
            if (_interactable.interactorsHovering.Count > 0)
                foundHand = _interactable.interactorsHovering[0].transform;
            else if (_interactable.interactorsSelecting.Count > 0)
                foundHand = _interactable.interactorsSelecting[0].transform;
        }

        StartControlWithHand(foundHand);
    }

    // 无参接口：可在 Inspector 的 Hover Exited / Select Exited 中直接绑定
    public void DeactivateJoystick()
    {
        StopControl();
    }

    private void StartControlWithHand(Transform hand)
    {
        _handTransform = hand;
        if (_handTransform != null)
        {
            _grabStartHandPos = _handTransform.position;
        }

        LockCameraHorizontalAxes();
        isActive = true;
    }

    private void StopControl()
    {
        _handTransform = null;
        isActive = false;
        currentDir = JoystickDir.Center;
        debugLocalDelta = Vector3.zero;
    }

    private void LockCameraHorizontalAxes()
    {
        Transform cam = Camera.main != null ? Camera.main.transform : transform;

        _lockedRight = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        _lockedForward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;

        if (_lockedRight.sqrMagnitude < 0.001f) _lockedRight = Vector3.right;
        if (_lockedForward.sqrMagnitude < 0.001f) _lockedForward = Vector3.forward;
    }

    private void Update()
    {
        if (isActive && _handTransform != null)
        {
            currentDir = EvaluateDirection();
        }
        else
        {
            currentDir = JoystickDir.Center;
        }

        Vector3 targetEuler = GetPresetEuler(currentDir);

        if (!smoothMove)
        {
            transform.localEulerAngles = targetEuler;
        }
        else
        {
            transform.localRotation = Quaternion.Slerp(
                transform.localRotation,
                Quaternion.Euler(targetEuler),
                Time.deltaTime * smoothSpeed
            );
        }
    }

    private JoystickDir EvaluateDirection()
    {
        Vector3 worldDelta = _handTransform.position - _grabStartHandPos;
        worldDelta.y = 0f;

        float rightMove = Vector3.Dot(worldDelta, _lockedRight);
        float forwardMove = Vector3.Dot(worldDelta, _lockedForward);

        float leftVal = -rightMove;
        float rightVal = rightMove;
        float backVal = -forwardMove;

        debugLocalDelta = new Vector3(rightMove, 0f, forwardMove);

        bool isLeft = leftVal >= moveThreshold;
        bool isRight = rightVal >= moveThreshold;
        bool isBack = backVal >= moveThreshold;

        float bestScore = 0f;
        JoystickDir bestDir = JoystickDir.Center;

        if (isLeft && leftVal > bestScore)
        {
            bestScore = leftVal;
            bestDir = JoystickDir.Left;
        }
        if (isRight && rightVal > bestScore)
        {
            bestScore = rightVal;
            bestDir = JoystickDir.Right;
        }
        if (isBack && backVal > bestScore)
        {
            bestScore = backVal;
            bestDir = JoystickDir.Back;
        }

        return bestDir;
    }

    private Vector3 GetPresetEuler(JoystickDir dir)
    {
        switch (dir)
        {
            case JoystickDir.Back: return backEuler;
            case JoystickDir.Left: return leftEuler;
            case JoystickDir.Right: return rightEuler;
            default: return centerEuler;
        }
    }
}
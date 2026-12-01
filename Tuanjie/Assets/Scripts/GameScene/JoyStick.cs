using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRSimpleInteractable))]
public class JoyStick : MonoBehaviour
{
    public enum JoystickDir
    {
        Center,
        Forward,
        Back,
        Left,
        Right
    }

    public Vector3 centerEuler;
    public Vector3 forwardEuler;
    public Vector3 backEuler;
    public Vector3 leftEuler;
    public Vector3 rightEuler;

    public Vector3 centerLocalPos;
    public Vector3 forwardLocalPos;
    public Vector3 backLocalPos;
    public Vector3 leftLocalPos;
    public Vector3 rightLocalPos;

    public float moveThreshold = 0.025f;
    public float maxHandDistance = 0.6f;
    public bool smoothMove = true;
    public float smoothSpeed = 18f;

    public JoystickDir currentDir = JoystickDir.Center;
    public bool isActive = false;
    public Vector3 debugAxisDelta;

    private XRSimpleInteractable _interactable;
    private IXRSelectInteractor _activeInteractor;
    private Transform _handTransform;
    private Vector3 _grabStartHandPos;
    private Vector3 _lockedRight;
    private Vector3 _lockedForward;

    public bool isBack, isForward, isRight, isLeft, isCenter;


    private void Awake()
    {
        _interactable = GetComponent<XRSimpleInteractable>();
        _interactable.selectEntered.AddListener(OnSelectEntered);
        _interactable.selectExited.AddListener(OnSelectExited);
    }

    private void OnDestroy()
    {
        _interactable.selectEntered.RemoveListener(OnSelectEntered);
        _interactable.selectExited.RemoveListener(OnSelectExited);
    }

    private void Reset()
    {
        centerEuler = transform.localEulerAngles;
        centerLocalPos = transform.localPosition;
        forwardLocalPos = centerLocalPos + new Vector3(0f, 0f, 0.015f);
        backLocalPos = centerLocalPos + new Vector3(0f, 0f, -0.015f);
        leftLocalPos = centerLocalPos + new Vector3(-0.015f, 0f, 0f);
        rightLocalPos = centerLocalPos + new Vector3(0.015f, 0f, 0f);
    }

    public void ActivateJoystick()
    {
        if (_activeInteractor != null || _interactable.interactorsSelecting.Count == 0) return;

        var first = _interactable.interactorsSelecting[0];
        _activeInteractor = first;
        StartControlWithHand(first.transform);
    }

    public void DeactivateJoystick()
    {
        StopControl();
    }

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        if (_activeInteractor != null && _activeInteractor != args.interactorObject) return;

        _activeInteractor = args.interactorObject;
        StartControlWithHand(args.interactorObject.transform);
    }

    private void OnSelectExited(SelectExitEventArgs args)
    {
        if (args.interactorObject == _activeInteractor || _interactable.interactorsSelecting.Count == 0)
        {
            StopControl();
        }
    }

    private void StartControlWithHand(Transform hand)
    {
        _handTransform = hand;
        _grabStartHandPos = _handTransform.position;
        LockCameraHorizontalAxes();
        isActive = true;
    }

    private void StopControl()
    {
        _activeInteractor = null;
        _handTransform = null;
        isActive = false;
        currentDir = JoystickDir.Center;
        debugAxisDelta = Vector3.zero;
    }

    private void LockCameraHorizontalAxes()
    {
        Transform cam = Camera.main.transform;
        _lockedRight = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        _lockedForward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
    }

    private void Update()
    {
        if (isActive && (!_activeInteractor.isSelectActive ||
            Vector3.Distance(_handTransform.position, _grabStartHandPos) > maxHandDistance))
        {
            StopControl();
        }

        currentDir = isActive ? EvaluateDirection() : JoystickDir.Center;
        SyncDirectionBools(currentDir);

        Vector3 targetEuler = GetPresetEuler(currentDir);
        Vector3 targetLocalPos = GetPresetLocalPos(currentDir);

        if (!smoothMove)
        {
            transform.localEulerAngles = targetEuler;
            transform.localPosition = targetLocalPos;
        }
        else
        {
            float t = Time.deltaTime * smoothSpeed;
            transform.localRotation = Quaternion.Slerp(
                transform.localRotation,
                Quaternion.Euler(targetEuler),
                t
            );
            transform.localPosition = Vector3.Lerp(
                transform.localPosition,
                targetLocalPos,
                t
            );
        }
    }

    private void SyncDirectionBools(JoystickDir dir)
    {
        isCenter = dir == JoystickDir.Center;
        isForward = dir == JoystickDir.Forward;
        isBack = dir == JoystickDir.Back;
        isLeft = dir == JoystickDir.Left;
        isRight = dir == JoystickDir.Right;
    }

    private JoystickDir EvaluateDirection()
    {
        Vector3 worldDelta = _handTransform.position - _grabStartHandPos;
        worldDelta.y = 0f;

        float rightMove = Vector3.Dot(worldDelta, _lockedRight);
        float forwardMove = Vector3.Dot(worldDelta, _lockedForward);

        debugAxisDelta = new Vector3(rightMove, 0f, forwardMove);

        float forwardVal = forwardMove;
        float backVal = -forwardMove;
        float rightVal = rightMove;
        float leftVal = -rightMove;

        float bestScore = 0f;
        JoystickDir bestDir = JoystickDir.Center;

        if (forwardVal >= moveThreshold && forwardVal > bestScore)
        {
            bestScore = forwardVal;
            bestDir = JoystickDir.Forward;
        }
        if (backVal >= moveThreshold && backVal > bestScore)
        {
            bestScore = backVal;
            bestDir = JoystickDir.Back;
        }
        if (leftVal >= moveThreshold && leftVal > bestScore)
        {
            bestScore = leftVal;
            bestDir = JoystickDir.Left;
        }
        if (rightVal >= moveThreshold && rightVal > bestScore)
        {
            bestScore = rightVal;
            bestDir = JoystickDir.Right;
        }

        return bestDir;
    }

    private Vector3 GetPresetEuler(JoystickDir dir)
    {
        switch (dir)
        {
            case JoystickDir.Forward: return forwardEuler;
            case JoystickDir.Back: return backEuler;
            case JoystickDir.Left: return leftEuler;
            case JoystickDir.Right: return rightEuler;
            default: return centerEuler;
        }
    }

    private Vector3 GetPresetLocalPos(JoystickDir dir)
    {
        switch (dir)
        {
            case JoystickDir.Forward: return forwardLocalPos;
            case JoystickDir.Back: return backLocalPos;
            case JoystickDir.Left: return leftLocalPos;
            case JoystickDir.Right: return rightLocalPos;
            default: return centerLocalPos;
        }
    }
}
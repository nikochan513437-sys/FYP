using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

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

    [Header("轴向映射（根据实际面板方向调整）")]
    public bool swapXZ = false;      // 如果前后左右轴颠倒，勾选此项
    public float leftSign = -1f;     // 左方向对应的符号（-1 或 1）
    public float backSign = -1f;     // 后方向对应的符号（-1 或 1）

    [Header("触发阈值与平滑")]
    public float moveThreshold = 0.025f; // 建议先用 0.025m，更容易触发
    public bool smoothMove = true;
    public float smoothSpeed = 18f;

    [Header("调试查看")]
    public JoystickDir currentDir = JoystickDir.Center;
    public bool isActive = false;
    public Vector3 debugLocalDelta;

    private Transform _handTransform;
    private Quaternion _baseRotation; // 接触瞬间记录的基准姿态，不随摇杆转动而偏移
    private Vector3 _grabStartHandPos;

    private void Reset()
    {
        centerEuler = transform.localEulerAngles;
    }

    // 绑定到 Hover Entered 或 Select Entered（有参版本）
    public void OnStartControl(BaseInteractionEventArgs args)
    {
        if (args.interactorObject != null)
        {
            _handTransform = args.interactorObject.transform;
            _grabStartHandPos = _handTransform.position;
            _baseRotation = transform.rotation;
            isActive = true;
        }
    }

    // 绑定到 Hover Exited 或 Select Exited（有参版本）
    public void OnStopControl(BaseInteractionEventArgs args)
    {
        StopControl();
    }

    // 无参备用方法，方便在 Inspector 直接选
    public void StopControl()
    {
        _handTransform = null;
        isActive = false;
        currentDir = JoystickDir.Center;
        debugLocalDelta = Vector3.zero;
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
        // 忽略上下(Y)高度差，只看水平面上的移动
        worldDelta.y = 0f;

        Transform refCam = Camera.main != null ? Camera.main.transform : transform;

        // 取得相机水平面上的“右”和“前”方向
        Vector3 camRight = Vector3.ProjectOnPlane(refCam.right, Vector3.up).normalized;
        Vector3 camForward = Vector3.ProjectOnPlane(refCam.forward, Vector3.up).normalized;

        // 投影到玩家视角的 左右 与 前后
        float rightMove = Vector3.Dot(worldDelta, camRight);   // > 0 往玩家右边移，< 0 往玩家左边移
        float forwardMove = Vector3.Dot(worldDelta, camForward); // > 0 往前推，< 0 往后拉

        float leftVal = -rightMove;   // > 0 表示往左
        float rightVal = rightMove;   // > 0 表示往右
        float backVal = -forwardMove; // > 0 表示往后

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
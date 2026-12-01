using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CargoHandling : MonoBehaviour
{
    public JoyStick JoyStick;
    public GameObject Cargo;
    public GameTutorialLoading gameTutorialLoading;
    public float moveSpeed = 1.5f;
    public float targetZ = 8f;
    public float targetX = 15f;

    private bool _movingBackward = false;
    private bool _hasStopped = false;
    private float _moveSign = 1f;
    public bool reached1;

    private void Start()
    {
        if (Cargo != null)
        {
            _moveSign = Cargo.transform.position.z <= targetZ ? 1f : -1f;
        }
    }

    private void Update()
    {
        if (gameTutorialLoading == null || gameTutorialLoading.gameStage == 7) return;
        if (Cargo == null || JoyStick == null || _hasStopped) return;

        if (JoyStick.isBack || JoyStick.currentDir == JoyStick.JoystickDir.Back)
        {
            _movingBackward = true;
        }
        else {
            _movingBackward = false;
        }

        if (_movingBackward)
        {
            Vector3 pos = Cargo.transform.position;
            float nextZ = pos.z + _moveSign * moveSpeed * Time.deltaTime;

            reached1 = (_moveSign > 0f && nextZ >= targetZ) ||
                           (_moveSign < 0f && nextZ <= targetZ);

            if (reached1)
            {
                pos.z = targetZ;
                Cargo.transform.position = pos;
                _movingBackward = false;
                _hasStopped = true;
            }
            else
            {
                pos.z = nextZ;
                Cargo.transform.position = pos;
            }
        }
    }
}
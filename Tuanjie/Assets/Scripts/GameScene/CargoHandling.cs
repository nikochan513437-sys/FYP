using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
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
    private bool _movingLeft = false;

    private float _moveSignZ = 1f;
    private float _moveSignX = 1f;

    public bool reached1;
    public bool reached2;

    public bool hasStoppedZ = false;
    public bool hasStoppedX = false;

    public AudioSource moveAudioSource;


    private void Start()
    {
        
        if (Cargo != null)
        {
            _moveSignZ = Cargo.transform.position.z <= targetZ ? 1f : -1f;
            _moveSignX = Cargo.transform.position.x <= targetX ? 1f : -1f;
        }
    }

    private void Update()
    {
        if (Cargo == null || JoyStick == null || gameTutorialLoading == null) return;

        if (gameTutorialLoading.gameStage == 7)
        {
            if (JoyStick.isBack || JoyStick.currentDir == JoyStick.JoystickDir.Back)
            {
                _movingBackward = true;
            }
            else
            {
                _movingBackward = false;
            }
        }
        else if (gameTutorialLoading.gameStage != 7)
        {
            _movingBackward = false;
        }

        if (gameTutorialLoading.gameStage == 8)
        {
            if (JoyStick.currentDir == JoyStick.JoystickDir.Left)
            {
                _movingLeft = true;
            }
            else
            {
                _movingLeft = false;
            }
        }
        else if (gameTutorialLoading.gameStage != 8)
        {
            _movingLeft = false;
        }

        if (_movingBackward)
        {
            Vector3 pos = Cargo.transform.position;
            float nextZ = pos.z + _moveSignZ * moveSpeed * Time.deltaTime;

            reached1 = (_moveSignZ > 0f && nextZ >= targetZ) ||
                       (_moveSignZ < 0f && nextZ <= targetZ);

            if (reached1)
            {
                pos.z = targetZ;
                Cargo.transform.position = pos;
                hasStoppedZ = true;
                _movingBackward = false;
            }
            else
            {
                pos.z = nextZ;
                Cargo.transform.position = pos;
            }
        }

        if (_movingLeft)
        {
            Vector3 pos = Cargo.transform.position;
            float nextX = pos.x + _moveSignX * moveSpeed * Time.deltaTime;

            reached2 = (_moveSignX > 0f && nextX >= targetX) ||
                       (_moveSignX < 0f && nextX <= targetX);

            if (reached2)
            {
                pos.x = targetX;
                Cargo.transform.position = pos;
                hasStoppedX = true;
                _movingLeft = false;
            }
            else
            {
                pos.x = nextX;
                Cargo.transform.position = pos;
            }
        }

        if (_movingBackward || _movingLeft)
        {
            if (!moveAudioSource.isPlaying)
            {
                moveAudioSource.Play();
            }
            else {
                StopMoveSound();
            }
        }

    }

    private void StopMoveSound()
    {
        if (moveAudioSource.isPlaying)
        {
            moveAudioSource.Stop();
        }
    }
}
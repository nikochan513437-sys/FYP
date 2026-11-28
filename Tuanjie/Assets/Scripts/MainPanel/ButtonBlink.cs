using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonBlink : MonoBehaviour
{
    private Material defMat;
    public Material lightMat;
    public float blinkInterval = 0.5f;
    private MeshRenderer render;
    public bool isBlinking;
    private float timer;

    private void Awake()
    {
        render = GetComponent<MeshRenderer>();
        defMat = GetComponent<MeshRenderer>().materials[0];
    }

    private void Update()
    {
        if (!isBlinking)
            return;
        timer += Time.deltaTime;
        if (timer >= blinkInterval) {
            timer = 0;
            if (render.material == defMat)
            {
                render.material = lightMat;
            }
            else { 
                render.material = defMat;
            }
        }
    }

    public void Blink() {
        isBlinking = true;
    }

    public void DisableBlink() { 
        isBlinking = false;
        render.material = defMat;
    }
}

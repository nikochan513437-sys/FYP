using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class AnimationToggle : MonoBehaviour
{
    [Header("ButtonSetting")]
    public KeyCode interactKey = KeyCode.E; // Here I default press E to interact

    [Header("Partner_Animation_Controller")]
    public string boolParameterName = "IsPlaying"; // Animator's bool name

    private Animator animator;
    private bool isAnimating = false;

    void Start()
    {
        // auto get animator component
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Detect press button moment
        if (Input.GetKeyDown(interactKey))
        {
            // Change False to True or True to False
             AnimationPlayLoop(!isAnimating);
        }
    }
    public void AnimationPlayOnce()//not work because animation is loop
    {
        animator.Play(boolParameterName, 0, 0f);
    }
    public void AnimationPlayLoop(bool state)//use this to play animation loop
    {
        isAnimating = state;

        if (animator != null)
        {
            animator.SetBool(boolParameterName, isAnimating);
        }
    }
}

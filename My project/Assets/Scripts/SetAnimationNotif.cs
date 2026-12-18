using System.Collections;
using UnityEngine;

public class SetAnimationNotif : MonoBehaviour
{
    [SerializeField] private Animator animation;

    [ContextMenu("test")]
    public void TriggerAnimation()
    {
        animation.SetBool("ShowNotif", true);
    }

    public void StopAnimation()
    {
        animation.SetBool("ShowNotif", false);
    }
}

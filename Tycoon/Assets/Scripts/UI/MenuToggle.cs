using UnityEngine;

public class MenuToggle : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private string name;
    public void SetHidden(bool value)
    {
        animator.SetBool(name, value);
    }
}
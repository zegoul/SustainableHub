using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private Animator anim;

    private bool isOpen = false;

    private void Start()
    {
        isOpen = false;
    }

    public void OnButtonPressed()
    {
        isOpen = !isOpen;
        anim.SetBool("IsOpen", isOpen);
    }
}

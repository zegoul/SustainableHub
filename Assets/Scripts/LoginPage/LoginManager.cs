using UnityEngine;
using TMPro;

public class LoginManager : MonoBehaviour
{
    [SerializeField] private Animator anim;

    [SerializeField] private TMP_InputField username;
    [SerializeField] private TMP_InputField password;

    public void OnLoginPressed()
    {
        anim.SetTrigger("Login");
    }

    public void Login()
    {
        PlayerPrefs.SetString("Username", username.text);
        SceneChangingManager.Instance.ChangeScene("App_Light");
    }
}
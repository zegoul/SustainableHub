using UnityEngine;
using TMPro;

public class ShowUsername : MonoBehaviour
{
    [SerializeField] private TMP_Text welcomeText;

    private void Start()
    {
        welcomeText.SetText("Hi, " + PlayerPrefs.GetString("Username"));
    }
}

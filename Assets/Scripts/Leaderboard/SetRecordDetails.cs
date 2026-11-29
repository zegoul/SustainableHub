using UnityEngine;
using TMPro;

public class SetRecordDetails : MonoBehaviour
{
    [SerializeField] private TMP_Text name_text;
    [SerializeField] private TMP_Text score_text;

    public void SetName(string name)
    {
        name_text.SetText(name);
    }

    public void SetScore(int score)
    {
        score_text.SetText(score.ToString());
    }
}

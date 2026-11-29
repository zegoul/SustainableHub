using UnityEngine;
using TMPro;

public class DisplayPoints : MonoBehaviour
{
    [SerializeField] private TMP_Text[] m_Text;

    private void OnEnable()
    {
        AppEvents.Instance.onPointChange += UpdateText;
    }

    private void OnDisable()
    {
        AppEvents.Instance.onPointChange -= UpdateText;
    }

    private void Start()
    {
        foreach (TMP_Text text in m_Text)
        {
            text.SetText(PointsManager.Instance.Points.ToString());
        }
    }

    public void UpdateText()
    {
        foreach (TMP_Text text in m_Text)
        {
            text.SetText(PointsManager.Instance.Points.ToString());
        }
    }
}
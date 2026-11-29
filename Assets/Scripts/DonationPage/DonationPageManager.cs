using UnityEngine;

public class DonationPageManager : MonoBehaviour
{
    [SerializeField]
    private int DonationPoints = 15;

    public void RedirectToURL(string url)
    {
        Application.OpenURL(url);
        PointsManager.Instance.ChangePoints(DonationPoints);
    }
}

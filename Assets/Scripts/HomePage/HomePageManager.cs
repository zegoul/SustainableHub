using UnityEngine;

public class HomePageManager : MonoBehaviour
{
    public void RewardPoints(int amount)
    {
        PointsManager.Instance.ChangePoints(amount);
    }
}

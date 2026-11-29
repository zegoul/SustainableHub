using System.Collections;
using UnityEngine;

public class PointsManager : MonoBehaviour
{
    public static PointsManager Instance;

    public int Points { get; private set; } = 0;

    [SerializeField]
    private float TimeBetweenPointChange = 0.05f;

    [SerializeField]
    private Leaderboard leaderboard;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this);
        }
    }

    public void ChangePoints(int amount)
    {
        int finalPoints = Points + amount;
        StopAllCoroutines();
        StartCoroutine(PointChangeAnimation(finalPoints, amount));
    }

    public void SetPoints(int amount)
    {
        Points = amount;
        AppEvents.Instance.PointChange();
    }

    IEnumerator PointChangeAnimation(int final, int totalChangeAmount)
    {
        while (Points != final)
        {
            Points += 1 * (int)Mathf.Sign(totalChangeAmount);
            AppEvents.Instance.PointChange();
            yield return new WaitForSeconds(TimeBetweenPointChange);
        }

        yield return leaderboard.SubmitScoreRoutine(Points);
    }
}
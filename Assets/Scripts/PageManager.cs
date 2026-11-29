using System.Collections;
using UnityEngine;

public class PageManager : MonoBehaviour
{
    [SerializeField]
    private GameObject Homepage;
    [SerializeField]
    private GameObject DonationPage;
    [SerializeField]
    private GameObject RewardsPage;
    [SerializeField]
    private GameObject Pages;
    [SerializeField]
    private GameObject AboutPage;

    [SerializeField]
    private Animator anim;

    private GameObject currentPage;

    private void Awake()
    {
        DonationPage?.SetActive(false);
        Pages?.SetActive(false);
        AboutPage?.SetActive(false);
        Homepage?.SetActive(true);
        currentPage = Homepage;
    }

    public void ChangePage(string page)
    {
        StartCoroutine(StartTransitioning(page));
    }

    IEnumerator StartTransitioning(string page)
    {
        anim.SetBool("IsChanging", true);

        yield return new WaitForSeconds(anim.GetCurrentAnimatorClipInfo(0).Length);

        currentPage.SetActive(false);

        switch (page)
        {
            case "Homepage":
                Homepage?.SetActive(true);
                currentPage = Homepage;
                break;
            case "DonationPage":
                DonationPage?.SetActive(true);
                currentPage = DonationPage;
                break;
            case "Pages":
                Pages?.SetActive(true);
                currentPage = Pages;
                break;
            case "RewardsPage":
                RewardsPage?.SetActive(true);
                currentPage = RewardsPage;
                break;
            case "AboutPage":
                AboutPage?.SetActive(true);
                currentPage = AboutPage;
                break;
        }

        anim.SetBool("IsChanging", false);
    }
}

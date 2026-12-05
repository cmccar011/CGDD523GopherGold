using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndScreen : MonoBehaviour
{
    private struct RacerProfile
    {
        public string Name;
        public Color TextColor;
        public System.Func<EndScreen, Sprite> GetWinSprite;

        public RacerProfile(string name, Color textColor, System.Func<EndScreen, Sprite> getWinSprite)
        {
            Name = name;
            TextColor = textColor;
            GetWinSprite = getWinSprite;
        }
    }

    public static EndScreen instance;

    public TMP_Text raceResultsText;
    public TMP_Text winner;
    public TMP_Text secondp;
    public TMP_Text thirdp;
    public TMP_Text fourthp;

    public Sprite timmyGreenwin;
    public Sprite janeRedwin;
    public Sprite yellowPopewin;
    public Sprite blueTobywin;

    public Image winImage;
    public GameObject resultsPanel;
    public GameObject coinCanvas;
    public float showDelay = 1f;
    public string startScene = "StartScreenGoph";
    public GameObject finishBannerCanvas;
    public TMP_Text finishBannerText;
    public float finishBannerDuration = 4f;

    private Coroutine finishBannerCoroutine;

    public int goldPerCoin = 10000;
    public int[] placementBonus = { 50000, 40000, 25000, 15000 };

    // Hardcoded character-to-color and win-sprite pairings
    private static readonly RacerProfile[] RacerProfiles =
    {
        new RacerProfile("Jane",  new Color(0.90f, 0.20f, 0.20f), s => s.janeRedwin),
        new RacerProfile("Timmy", new Color(0.20f, 0.80f, 0.30f), s => s.timmyGreenwin),
        new RacerProfile("Pope",  new Color(0.98f, 0.82f, 0.15f), s => s.yellowPopewin),
        new RacerProfile("Toby",  new Color(0.20f, 0.55f, 0.95f), s => s.blueTobywin),
    };

    private List<(string name, int gold)> results = new List<(string name, int gold)>();
    private RaceCameraTargets cameraTargets;
    private bool resultsShown;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        cameraTargets = FindAnyObjectByType<RaceCameraTargets>();
        resultsPanel.SetActive(false);
        if (finishBannerCanvas != null) finishBannerCanvas.SetActive(false);
    }

    private void Update()
    {
        if (resultsShown && Input.GetKeyDown(KeyCode.Space)) PlayAgain();
    }

    private void OnTriggerEnter(Collider other)
    {
        MinecartController cart = other.GetComponentInParent<MinecartController>();
        string racer = RacerName(other.transform);
        if (cart == null || racer == null || results.Exists(r => r.name == racer)) return;

        int bonus = placementBonus[Mathf.Min(results.Count, placementBonus.Length - 1)];
        int coins = other.GetComponentInParent<PlayerCoinCounter>().coinCount;
        results.Add((racer, coins * goldPerCoin + bonus));

        if (cameraTargets != null) cameraTargets.SetTracked(cart, false);
        cart.Eliminate();
        cart.enabled = false;

        if (MinecartController.All.Count == 0)
        {
            if (finishBannerCoroutine != null) StopCoroutine(finishBannerCoroutine);
            if (finishBannerCanvas != null) finishBannerCanvas.SetActive(false);
            StartCoroutine(ShowResults());
        }
        else
        {
            if (finishBannerCoroutine != null) StopCoroutine(finishBannerCoroutine);
            finishBannerCoroutine = StartCoroutine(ShowFinishBanner(racer));
        }
    }
    private IEnumerator ShowFinishBanner(string racerName)
    {
        if (finishBannerCanvas == null || finishBannerText == null) yield break;

        finishBannerText.SetText(racerName + " has finished the race");
        if (TryGetProfile(racerName, out RacerProfile profile))
        {
            finishBannerText.color = profile.TextColor;
        }

        finishBannerCanvas.SetActive(true);
        yield return new WaitForSeconds(finishBannerDuration);
        finishBannerCanvas.SetActive(false);
        finishBannerCoroutine = null;
    }
    private IEnumerator ShowResults()
    {
        yield return new WaitForSeconds(showDelay);

        if (finishBannerCanvas != null) finishBannerCanvas.SetActive(false);

        results = results.OrderByDescending(r => r.gold).ToList();

        if (results.Count > 0 && TryGetProfile(results[0].name, out RacerProfile firstProfile))
        {
            winImage.sprite = firstProfile.GetWinSprite(this);
        }

        TMP_Text[] texts = { winner, secondp, thirdp, fourthp };
        for (int i = 0; i < texts.Length; i++)
        {
            if (i < results.Count)
            {
                string racerName = results[i].name;
                int gold = results[i].gold;
                texts[i].SetText((i > 0 ? (i + 1) + ". " : "") + racerName + " - " + gold.ToString("N0") + " gold");

                if (TryGetProfile(racerName, out RacerProfile profile))
                {
                    texts[i].color = profile.TextColor;
                }
            }
            else
            {
                texts[i].SetText("");
            }
        }

        coinCanvas.SetActive(false);
        resultsPanel.SetActive(true);
        resultsShown = true;
    }

    private void PlayAgain()
    {
        resultsShown = false;

        GameObject temp = new GameObject();
        DontDestroyOnLoad(temp);
        foreach (GameObject root in temp.scene.GetRootGameObjects())
        {
            if (root.name != "[DOTween]" && root.GetComponent<MainMusicManager>() == null) Destroy(root);
        }

        SceneManager.LoadScene(0);
    }

    private string RacerName(Transform t)
    {
        for (; t != null; t = t.parent)
        {
            foreach (RacerProfile profile in RacerProfiles)
            {
                if (t.CompareTag(profile.Name)) return profile.Name;
            }
        }
        return null;
    }

    private static bool TryGetProfile(string racerName, out RacerProfile profile)
    {
        foreach (RacerProfile p in RacerProfiles)
        {
            if (p.Name == racerName)
            {
                profile = p;
                return true;
            }
        }
        profile = default;
        return false;
    }
}
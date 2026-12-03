using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndScreen : MonoBehaviour
{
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

    public int goldPerCoin = 10000;
    public int[] placementBonus = { 50000, 40000, 25000, 15000 };

    private readonly string[] racerNames = { "Timmy", "Jane", "Toby", "Pope" };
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
    }

    private void Update()
    {
        if (resultsShown && Input.GetKeyDown(KeyCode.Space)) PlayAgain(); //too lazy for input hookup
    }

    private void OnTriggerEnter(Collider other)
    {
        MinecartController cart = other.GetComponentInParent<MinecartController>();
        string racer = RacerName(other.transform);
        if (cart == null || racer == null || results.Exists(r => r.name == racer)) return;

        int bonus = placementBonus[Mathf.Min(results.Count, placementBonus.Length - 1)]; //applies the bonus to the racer, then reduces the value by 1 getting rid of the first bonus in lsit
        int coins = other.GetComponentInParent<PlayerCoinCounter>().coinCount; //gets coincounter from players and adds it to coinCount for each player
        results.Add((racer, coins * goldPerCoin + bonus));//adds the coin counter bonus (coin * 10k)

        if (cameraTargets != null) cameraTargets.SetTracked(cart, false);//gets next target for cam after racer went through
        cart.Eliminate(); //removes cart/player
        cart.enabled = false;

        if (MinecartController.All.Count == 0) StartCoroutine(ShowResults());
    }

    private IEnumerator ShowResults()
    {
        yield return new WaitForSeconds(showDelay);

        results = results.OrderByDescending(r => r.gold).ToList(); //orderbydescending goes high to low and makes a list holy ezpz

        Sprite[] winSprites = { timmyGreenwin, janeRedwin, blueTobywin, yellowPopewin };
        winImage.sprite = winSprites[System.Array.IndexOf(racerNames, results[0].name)];

        TMP_Text[] texts = { winner, secondp, thirdp, fourthp };
        for (int i = 0; i < texts.Length; i++)
        {
            texts[i].SetText(i < results.Count ? (i > 0 ? (i + 1) + ". " : "") + results[i].name + " - " + results[i].gold.ToString("N0") + " gold" : "");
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

        SceneManager.LoadScene(startScene);
    }

    private string RacerName(Transform t)
    {
        for (; t != null; t = t.parent)
        {
            foreach (string name in racerNames)
            {
                if (t.CompareTag(name)) return name;
            }
        }
        return null;
    }
}
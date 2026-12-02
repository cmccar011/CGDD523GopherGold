using System.Collections;
using System.Collections.Generic;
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
    public float showDelay = 1f;
    public string startScene = "StartScreenGoph";

    public bool win = false;

    private readonly string[] racerNames = { "Timmy", "Jane", "Toby", "Pope" };//readonly so it isn't tweakable
    private readonly List<string> finishOrder = new List<string>(); //^
    private RaceCameraTargets cameraTargets;
    private bool resultsShown;

    [Header("ScoreInfo")]

    private CoinScoreUI coinReference;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        cameraTargets = FindAnyObjectByType<RaceCameraTargets>(); //clean way to find the gophs
        resultsPanel.SetActive(false); //makes sure it's off to begin with
    }

    private void Update()
    {
        if (resultsShown && Input.GetKeyDown(KeyCode.Space)) PlayAgain(); //i was too lazy to do another inputaction
    }

    private void OnTriggerEnter(Collider other)
    {
        MinecartController cart = other.GetComponentInParent<MinecartController>();
        string racer = RacerName(other.transform);
        if (cart == null || racer == null || finishOrder.Contains(racer)) return;

        finishOrder.Add(racer);

        if (!win)
        {
            win = true;
            winner.SetText(racer);
            winImage.sprite = WinSprite(racer);
        }

        if (cameraTargets != null) cameraTargets.SetTracked(cart, false);
        cart.Eliminate();
        cart.enabled = false;

        if (MinecartController.All.Count == 0) StartCoroutine(ShowResults());
    }

    private IEnumerator ShowResults()
    {
        yield return new WaitForSeconds(showDelay);

        TMP_Text[] places = { null, secondp, thirdp, fourthp };
        for (int i = 1; i < places.Length; i++)
        {
            places[i].SetText(i < finishOrder.Count ? (i + 1) + ". " + finishOrder[i] : "");
        }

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
            if (root.name != "[DOTween]") Destroy(root);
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

    private Sprite WinSprite(string racer)
    {
        switch (racer)
        {
            case "Timmy": return timmyGreenwin;
            case "Jane": return janeRedwin;
            case "Toby": return blueTobywin;
            default: return yellowPopewin;
        }
    }
}
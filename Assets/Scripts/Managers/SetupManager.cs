using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class SetupManager : MonoBehaviour
{
    public List<GameObject> playerList;
    public int playerTotal = 0;
    public Transform[] startPos;
    public CoinScoreUI coinScoreUI;

    //public List<TMP_Text> playerTexts = new List<TMP_Text>();

    [Header("Player UI")]
    public GameObject[] gopherImages = new GameObject[4];
    public GameObject[] gopherCoinCounters = new GameObject[4];

    void Start()
    {
        //hide the gopher sprite ui at start
        for (int j = 0; j < 4; j++)
        { if (gopherImages[j] != null)
                gopherImages[j].SetActive(false);

            if (gopherCoinCounters[j] != null)
            gopherCoinCounters[j].SetActive(false);
        }
        int i = 0;
        
        foreach (GameObject g in GGameManager.instance.playerList)
        {
            GopherSetup setup = g.GetComponent<GopherSetup>();
            GameObject prefab = setup.ourGopher.gopherGame;

            int slot = setup.gopherIndex >= 0 && setup.gopherIndex < startPos.Length ? setup.gopherIndex : i; //picks the start point with gopherIndex (something new I added to gopher setup)
            Transform start = startPos[slot];

            g.transform.position = start.position; //moves the current player to that point

            GameObject spawnedGopher = Instantiate(prefab, g.transform);

            MinecartController cart = spawnedGopher.GetComponentInChildren<MinecartController>();
            if (cart != null)
                cart.SnapToStart(start.position); //to mcController I added this to snap the closest cart to the closest starting pos

            // Find the correct UI slot
         
            int uiSlot = coinScoreUI.GetSlotForGopher(setup.ourGopher, setup.gopherIndex);

            if (uiSlot >= 0 && uiSlot < 4)
            {
                if (gopherImages[uiSlot] != null)
                    gopherImages[uiSlot].SetActive(true);

                if (gopherCoinCounters[uiSlot] != null)
                    gopherCoinCounters[uiSlot].SetActive(true);

            }

            //find the coin counter on the newly spawned gopher
            PlayerCoinCounter counter = spawnedGopher.GetComponentInChildren<PlayerCoinCounter>();

            // connect the spawned gopher's counter to the UI
            if (counter != null)
            {
                coinScoreUI.AssignPlayerCounter(slot, counter);
            }

            i++;
        }
    }

    void OnPlayerJoined(PlayerInput pi)
    {
        print("Player Joined: " + pi.gameObject.name);
        pi.SwitchCurrentActionMap(pi.gameObject.name);
    }
}

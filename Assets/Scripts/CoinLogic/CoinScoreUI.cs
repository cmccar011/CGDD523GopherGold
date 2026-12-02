using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class CoinScoreUI : MonoBehaviour
{
    public int playerTotal = 0;

    [Header("Player Coin Counters")]
    public PlayerCoinCounter player1;
    public PlayerCoinCounter player2;
    public PlayerCoinCounter player3;
    public PlayerCoinCounter player4;

    [Header("Score Text")]
    public TMP_Text player1Text;
    public TMP_Text player2Text;
    public TMP_Text player3Text;
    public TMP_Text player4Text;

    [Header("Gopher For Each Slot")]
    public Gopher[] slotGophers = new Gopher[4];
    public int[] slotForSelectIndex = { 1, 2, 0, 3 };

    public void StartGame()
    {
        playerTotal = PlayerPrefs.GetInt("TotalPlayers");
        for (int i = 0; i <= playerTotal; i++) { }
    }

    void Update()
    {
        if (player1 != null && player1Text != null)                 // made these if statements so that it actually skips instead of having
               player1Text.text = player1.coinCount.ToString();     // multiple gophers assigned to the same UI coin counter
               
        if (player2 != null && player2Text != null) 
                player2Text.text = player2.coinCount.ToString();
        if (player3 != null && player3Text != null) 
                player3Text.text = player3.coinCount.ToString();
        if (player4 != null && player4Text != null) 
                player4Text.text = player4.coinCount.ToString();
    }

    public void AssignPlayerCounter(Gopher gopher, PlayerCoinCounter counter, int fallbackIndex) //slot gophers array holds the gopher asset for
    {                                                                                            //each new slot, assignplayercounter finds the slot 
        int index = FindSlot(gopher);                                                            //whose gopher matches, if that gopher isn't in the array it'll
                                                                                                 //use the fallback index
                                                                                                
        if (index < 0 && fallbackIndex >= 0 && fallbackIndex < slotForSelectIndex.Length)
            index = slotForSelectIndex[fallbackIndex];
        if (index < 0) index = fallbackIndex;
        Debug.Log("[CoinScoreUI] " + (gopher != null ? gopher.name : "null") + " -> slot " + index + " (" + counter.name + ")");
        AssignPlayerCounter(index, counter);
    }

    public int GetSlotForGopher(Gopher gopher, int fallbackIndex)
    {
        int index = FindSlot(gopher);

        if (index < 0 && fallbackIndex >= 0 && fallbackIndex < slotForSelectIndex.Length) ;
            index = slotForSelectIndex[fallbackIndex];

        if (index < 0)
            index = fallbackIndex;

        return index;
    }
    private int FindSlot(Gopher gopher)
    {
        if (gopher == null || slotGophers == null) return -1;

        int index = System.Array.IndexOf(slotGophers, gopher);
        if (index >= 0) return index;

        string clean = gopher.name.Replace("(Clone)", "").Trim();
        for (int i = 0; i < slotGophers.Length; i++)
        {
            if (slotGophers[i] != null && slotGophers[i].name == clean) return i;
        }
        return -1;
    }


    public void AssignPlayerCounter(int index, PlayerCoinCounter counter)
    {
        switch (index)
        {
            case 0:
                player1 = counter;
                break;

            case 1:
                player2 = counter;
                break;

            case 2:
                player3 = counter;
                break;

            case 3:
                player4 = counter;
                break;
        }
    }
}

using System.Collections;
using UnityEngine;

public class CoinCountVisibility : MonoBehaviour
{
    [Header("Coin UI Containers by Gopher Index")]
    [SerializeField] private GameObject index0CoinUI;
    [SerializeField] private GameObject index1CoinUI;
    [SerializeField] private GameObject index2CoinUI;
    [SerializeField] private GameObject index3CoinUI;

    private IEnumerator Start()
    {
        // Wait a couple of frames so player objects and SetupManager finish initializing
        yield return null;
        yield return null;
        RefreshCoinCounters();
    }

    public void RefreshCoinCounters()
    {
        bool[] activeIndices = new bool[4];
        var manager = GGameManager.instance;

        if (manager != null && manager.playerList != null)
        {
            foreach (GameObject playerObj in manager.playerList)
            {
                if (playerObj == null || !playerObj.activeInHierarchy) continue;

                // GopherSetup may be on the player root or on a child/parent
                GopherSetup setup = playerObj.GetComponent<GopherSetup>();
                if (setup == null) setup = playerObj.GetComponentInChildren<GopherSetup>();
                if (setup == null) setup = playerObj.GetComponentInParent<GopherSetup>();

                if (setup == null) continue;

                int idx = setup.gopherIndex;

                // Fallback: if gopherIndex wasn't set (-1), check if ourGopher matches an entry in gData
                if (idx < 0 && setup.ourGopher != null && setup.gData != null)
                {
                    for (int i = 0; i < setup.gData.Length; i++)
                    {
                        if (setup.gData[i] == setup.ourGopher)
                        {
                            idx = i;
                            break;
                        }
                    }
                }

                if (idx >= 0 && idx < activeIndices.Length)
                {
                    activeIndices[idx] = true;
                }
            }
        }

        if (index0CoinUI != null) index0CoinUI.SetActive(activeIndices[0]);
        if (index1CoinUI != null) index1CoinUI.SetActive(activeIndices[1]);
        if (index2CoinUI != null) index2CoinUI.SetActive(activeIndices[2]);
        if (index3CoinUI != null) index3CoinUI.SetActive(activeIndices[3]);
    }
}
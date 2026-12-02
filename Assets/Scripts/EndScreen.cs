using System;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class EndScreen : MonoBehaviour

{
    public static EndScreen instance;

    [Serialize] public TMP_Text raceResultsText;
    public TMP_Text winner;
    public TMP_Text secondp;
    public TMP_Text thirdp;
    public TMP_Text fourthp;

    public Sprite timmyGreenwin;
    public Sprite janeRedwin;
    public Sprite yellowPopewin;
    public Sprite blueTobywin;

    public Image winImage; 

    public bool win = false;


    public bool second = false;
    public bool third = false;

    public bool fourth = false;

    private SetupManager set;

    private int i = 0;


    void Start()
    {
        /*
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        /*
        instance = this;
        DontDestroyOnLoad(this.gameObject);
        */

    }

    //set.playerList.
    private void OnTriggerEnter(Collider other)
    {
        print("ha");
        while (set.playerList.Count() < i)
        {
            if (win == false)
            {
                if (other.CompareTag("Timmy"))
                {
                    winner.SetText("Timmy");
                    win = true;
                    winImage.sprite = timmyGreenwin;

                    i++;
                }
                else if (other.CompareTag("Jane"))
                {
                    winner.SetText("Jane");
                    win = true;
                    winImage.sprite = janeRedwin;
                    i++;
                }
                else if (other.CompareTag("Toby"))
                {
                    winner.SetText("Toby");
                    win = true;
                    winImage.sprite = blueTobywin;
                    i++;

                }
                else if (other.CompareTag("Pope"))
                {
                    winner.SetText("Pope");
                    win = true;
                    winImage.sprite = yellowPopewin;
                    i++;
                }
                win = true; 
            }


            if (i == 1)
            {
                if (other.CompareTag("Timmy"))
                {
                    secondp.SetText("Timmy");
                    i++;
                }
                else if (other.CompareTag("Jane"))
                {
                    secondp.SetText("Jane");
                    i++;
                }
                else if (other.CompareTag("Toby"))
                {
                    secondp.SetText("Toby");
                    i++;

                }
                else if (other.CompareTag("Pope"))
                {
                    secondp.SetText("Pope");
                    i++;
                }
            }
                //3rd place
                if (i == 2)
                {
                    if (other.CompareTag("Timmy"))
                    {
                        thirdp.SetText("Timmy");
                        i++;
                    }
                    else if (other.CompareTag("Jane"))
                    {
                        thirdp.SetText("Jane");
                        i++;
                    }
                    else if (other.CompareTag("Toby"))
                    {
                        thirdp.SetText("Toby");
                        i++;

                    }
                    else if (other.CompareTag("Pope"))
                    {
                        thirdp.SetText("Pope");
                        i++;
                    }
                }

                    //4th place
                    if (i == 3)
                    {
                        if (other.CompareTag("Timmy"))
                        {
                            fourthp.SetText("Timmy");
                            i++;
                        }
                        else if (other.CompareTag("Jane"))
                        {
                            fourthp.SetText("Jane");
                            i++;
                        }
                        else if (other.CompareTag("Toby"))
                        {
                            fourthp.SetText("Toby");
                            i++;

                        }
                        else if (other.CompareTag("Pope"))
                        {
                            fourthp.SetText("Pope");
                            i++;
                        }
                    }
                    print("done");
                }

            /*
        while (set.playerList.Count() < i)
        {
            if (other.CompareTag("Timmy"))
            {
                winner.SetText("Timmy");
                i++;
            }
        }
            */
        if (set.playerList.Count() == i)
        {
           // backgroundImage = OnBecameVisible; 
        }
    }




    // Start with an empty results display
    // raceResultsText.text = "";

    // Go through every race result
    /*foreach (string result in CartGoal.raceResults)
    {
        // Add the result to the screen
        raceResultsText.text += result + "\n";
    }*/
    void Update()
    {
        instance = this;
        DontDestroyOnLoad(this.gameObject);
    }
}

using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;


public class GopherSetup : MonoBehaviour

  
 {
    [SerializeField]  public Gopher[] gData = new Gopher[4];

    public Gopher ourGopher;
    public int gopherIndex = -1;
    void Start()
    {
        DontDestroyOnLoad(this);
    }

    void Update()
    {
        
    }

    public void SelectGopherData(int i)
    {
        ourGopher = gData[i];
        gopherIndex = i;

    }


}

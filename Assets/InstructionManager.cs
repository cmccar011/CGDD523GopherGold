using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class InstructionManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void OnStartGame()
    {
        gameObject.GetComponent<PlayerInputManager>().enabled = false;
        this.enabled = false;
        SceneManager.LoadScene(1);

    }
}

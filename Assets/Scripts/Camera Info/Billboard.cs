using UnityEngine;

public class Billboard : MonoBehaviour
{

    public bool isBillboarded = true;

    private void LateUpdate()
    {
        IsBillboarding();
    }
    void IsBillboarding()
    {
        if (isBillboarded)
            transform.rotation = Quaternion.Euler(0f, Camera.main.transform.rotation.eulerAngles.y, 0f);
        else
            transform.rotation = Camera.main.transform.rotation;
    }
}

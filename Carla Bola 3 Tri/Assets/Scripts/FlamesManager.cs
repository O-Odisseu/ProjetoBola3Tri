using Unity.VisualScripting;
using UnityEditor.Animations;
using UnityEngine;

public class FlamesManager : MonoBehaviour
{
    private GameObject myFlame;

    void Start()
    {
        myFlame.GetComponentInChildren<GameObject>();
        myFlame.SetActive(false);
    }

    public void LitTorch()
    {
        myFlame.SetActive(true);
    }
}

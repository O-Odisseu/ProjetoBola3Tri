using Unity.VisualScripting;
using UnityEngine;

public class FlamesManager : MonoBehaviour
{
    [SerializeField] private GameObject myFlame;

    void Start()
    {
        myFlame.SetActive(false);
    }

    public void LitTorch()
    {
        myFlame.SetActive(true);
    }
}

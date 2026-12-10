using TMPro;
using UnityEngine;

public class EndScreen : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI GameOverText;

    [SerializeField]
    TextMeshProUGUI TrueCountText;
    
    [SerializeField]
    TextMeshProUGUI FalseCountText;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void SetParameters(int TrueCount, int FalseCount, bool Won)
    {
        TrueCountText.text = TrueCount.ToString();
        FalseCountText.text = FalseCount.ToString();
        GameOverText.text = Won ? "You Won!" : "You Lost!";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

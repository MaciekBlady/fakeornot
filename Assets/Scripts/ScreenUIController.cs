using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScreenUIController : MonoBehaviour
{
    [SerializeField]
    private List<Sprite> m_ScreenSprites = new List<Sprite>();

    [SerializeField]
    private Image m_Image = null;

    [SerializeField]
    private Button m_Button = null;

    void Start()
    {
        m_Button.onClick.AddListener(HandleClicked);
        ShowNextMap();
    }
    
    void HandleClicked()
    {
        ShowNextMap();
    }

    void ShowNextMap()
    {
        Sprite MapSprite = GameManager.Instance.GetSpriteOfMap();
        m_Image.sprite = MapSprite;
    }

    
}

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

    private int m_ImageIndex = 0;

    void Start()
    {
        m_Button.onClick.AddListener(HandleClicked);
        SetImage(0);
    }
    
    void HandleClicked()
    {
        SetImage(m_ImageIndex + 1);
    }

    void SetImage(int index)
    {
        if(m_ScreenSprites.Count == 0)
        {
            Debug.LogErrorFormat("Empty {0} in {1}", nameof(m_ScreenSprites), name);
            return;
        }

        m_ImageIndex = index % m_ScreenSprites.Count;
        m_Image.sprite = m_ScreenSprites[m_ImageIndex];
    }

    public void SetImage(Sprite spriteImage)
    {
        m_Image.sprite = spriteImage;
    }
}

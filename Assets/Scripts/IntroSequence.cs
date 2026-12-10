using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class IntroSequence : MonoBehaviour
{
    [SerializeField]
    private List<Sprite> m_Sprites = new List<Sprite> ();
    
    [SerializeField]
    private List<string> m_Subtitles = new List<string> ();

    [SerializeField]
    private Image m_Image = null;

    [SerializeField]
    private TextMeshProUGUI m_TextBox;

    [SerializeField]
    private int m_NextSceneIndex = 1;

    private int m_ImageIndex = 0;

    private int m_SubtitleIndex = 0;


    public void NextImage()
    {
        m_Image.sprite = m_Sprites [m_ImageIndex];
        m_ImageIndex = (m_ImageIndex + 1) % m_Sprites.Count;
    }

    public void NextSubtitle()
    {
        m_TextBox.text = m_Subtitles[m_SubtitleIndex];
        m_SubtitleIndex = (m_SubtitleIndex + 1) % m_Subtitles.Count;
    }

    public void LoadNextScene()
    {
        SceneManager.LoadSceneAsync(m_NextSceneIndex, LoadSceneMode.Single);
    }
}

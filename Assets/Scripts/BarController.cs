using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class BarController : MonoBehaviour
{
    [SerializeField]
    private Scrollbar m_Scrollbar = null;

    void Start()
    {
        GameManager.Instance.OnMeterUpdated += HandleMeterUpdated;
    }

    private void HandleMeterUpdated(float Old, float Current)
    {
        m_Scrollbar.size = Current;
    }
}

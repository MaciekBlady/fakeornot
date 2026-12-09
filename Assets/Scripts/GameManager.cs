using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : ASingleton<GameManager>
{
    //[SerializeField]
    InputSystem_Actions m_InputActions = null;

    private bool m_PhoneShown = false;

    public Action<bool> OnTogglePhoneRequested;

    void Start()
    {
        if (m_InputActions == null)
        {
            m_InputActions = new InputSystem_Actions();
            m_InputActions.Player.Enable();

            m_InputActions.Player.TogglePhone.started += TogglePhoneShown;

        }
    }

    public void OnDisable()
    {
        if(m_InputActions != null)
        {
            m_InputActions.Player.Disable();
        }
    }

    void TogglePhoneShown(InputAction.CallbackContext context)
    {
        m_PhoneShown = !m_PhoneShown;

        Debug.LogFormat("Toggle phone requested {0}", m_PhoneShown);
        OnTogglePhoneRequested.Invoke(m_PhoneShown);
    }
}

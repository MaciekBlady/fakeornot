using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : ASingleton<GameManager>
{
    [SerializeField]
    private ScriptablePostData PostDataAsset;

    private ScriptablePostData PostData;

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
        PostData = ScriptableObject.CreateInstance<ScriptablePostData>();
    }


    public void OnDisable()
    {
        if(m_InputActions != null)
        {
            m_InputActions.Player.Disable();
        }
    }

    void RandomizeNewPost()
    {
        int PostIndex = UnityEngine.Random.Range(0, PostData.Data.Length);
    }

    void TogglePhoneShown(InputAction.CallbackContext context)
    {
        m_PhoneShown = !m_PhoneShown;

        Debug.LogFormat("Toggle phone requested {0}", m_PhoneShown);
        OnTogglePhoneRequested.Invoke(m_PhoneShown);
    }
}



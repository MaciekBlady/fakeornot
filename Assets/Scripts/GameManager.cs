using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : ASingleton<GameManager>
{
    [SerializeField]
    private ScriptablePostData PostDataAsset;

    [SerializeField]
    public string[] Events;

    private ScriptablePostData PostData;

    InputSystem_Actions m_InputActions = null;

    private bool m_PhoneShown = false;
    public Action<bool> OnTogglePhoneRequested;

    private PostInfo CurrentPost;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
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

    void RandomizeNewPost()
    {
        int PostIndex = Random.Range(0, PostData.Data.Length);
        PostInfo PostDataInstance = PostData.Data[PostIndex];
        CreateNewPost(PostDataInstance);
    }

    void CreateNewPost(PostInfo Post)
    {
        CurrentPost = Post;
    }

    void OnPostJudged(TrueOrFalseValue TrueOrFalse)
    {
        switch (TrueOrFalse)
        {
            case TrueOrFalseValue.True:
            AddEvent(CurrentPost.OnTrueSelectedEvent);

            break;

            case TrueOrFalseValue.False:
            AddEvent(CurrentPost.OnFalseSelectedEvent);

            break;
        }
    }

    void AddEvent(string Event)
    {
        Events.Add(Event);
    }
    
    void RemoveEvent(string Event)
    {
        Events.Remove(Event);
    }

    void TogglePhoneShown(InputAction.CallbackContext context)
    {
        m_PhoneShown = !m_PhoneShown;

        Debug.LogFormat("Toggle phone requested {0}", m_PhoneShown);
        OnTogglePhoneRequested.Invoke(m_PhoneShown);
    }
}



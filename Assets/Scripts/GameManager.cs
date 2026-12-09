using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public class GameManager : ASingleton<GameManager>
{
    [SerializeField]
    private ScriptablePostData PostDataAsset;

    [SerializeField]

    private CharacterData CharacterDataAsset;

    [SerializeField]
    public List<string> Events = new List<string>();

    private bool IsVisitorTimerActive;



    private ScriptablePostData PostData;

    InputSystem_Actions m_InputActions = null;

    private bool m_PhoneShown = false;

    public Action<bool> OnTogglePhoneRequested;

    private PostInfo CurrentPost;
    private float VisitorTimer = 0;
    private float SecondsToWait;
    private List<int> AlreadyVisitedIDs = new List<int>();
    private CharacterData CharacterData;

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
        CharacterData = ScriptableObject.CreateInstance<CharacterData>();
    }

    public void Update()
    {
        if (IsVisitorTimerActive)
        {
            if (VisitorTimer < SecondsToWait)
            {
                VisitorTimer += Time.deltaTime;
            }
            else
            {
                IsVisitorTimerActive = false;
                VisitorTimer = 0;
                ChooseNewVisitor();
            }
        }
    }

    void OnDisable()
    {
        if(m_InputActions != null)
        {
            m_InputActions.Player.Disable();
        }
    }

    void RandomizeNewPost()
    {
        List<PostInfo> ValidPosts = new List<PostInfo>();
        foreach(PostInfo Info in PostData.Data)
        {
            if (CheckConditions(Info.Conditions))
            {
                if (!Info.IsRetriggerable)
                {
                    if (Events.Contains(Info.OnFalseSelectedEvent) || Events.Contains(Info.OnTrueSelectedEvent))
                    {
                        continue;
                    }
                }

                ValidPosts.Add(Info);
            }
        }
        int PostIndex = UnityEngine.Random.Range(0, ValidPosts.Count);
        CreateNewPost(ValidPosts[PostIndex]);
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

    bool CheckConditions(string[] Conditions)
    {
        foreach (string Condition in Conditions)
        {
            if (!Events.Contains(Condition))
            {
                return false;
            }
        }
        return true;
    }

    void StartVisitorTimer()
    {
        SecondsToWait = UnityEngine.Random.Range(30, 80);
        IsVisitorTimerActive = true;
    }

    void ChooseNewVisitor()
    {
        List<CharacterInfo> ValidChars = new List<CharacterInfo>();
        foreach(CharacterInfo Visitor in CharacterDataAsset.Data)
        {
            if (CheckConditions(Visitor.Conditions))
            {
                if (!Visitor.IsRetriggerable)
                {
                    if (AlreadyVisitedIDs.Contains(Visitor.VisitorID))
                    {
                        continue;
                    }
                }

                ValidChars.Add(Visitor);
            }
        }
        int CharIndex = UnityEngine.Random.Range(0, ValidChars.Count);
    }

    void TogglePhoneShown(InputAction.CallbackContext context)
    {
        m_PhoneShown = !m_PhoneShown;

        Debug.LogFormat("Toggle phone requested {0}", m_PhoneShown);
        OnTogglePhoneRequested.Invoke(m_PhoneShown);
    }
}



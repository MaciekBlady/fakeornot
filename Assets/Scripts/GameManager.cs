using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


public class GameManager : ASingleton<GameManager>
{
    struct PendingNotification
    {
        public float RequestedTimestamp;

        public NotificationConsequence Data;
    }

    [SerializeField]
    private ScriptablePostData PostData;

    [SerializeField]
    private MapInfo MapData;

    [SerializeField]
    private CharacterData CharacterData;

    [SerializeField]
    public List<string> Events = new List<string>();


    private bool IsVisitorTimerActive;

    [SerializeField]
    private GameObject NewsFeed;

    [SerializeField]
    private GameObject CharacterRig;

    [SerializeField]
    private float m_EvaluationMeterTickValue = 0.04f;

    [SerializeField]
    private float m_EvaluationMeterFailurePenalty = 20.0f;

    [SerializeField]
    private float m_EvaluationMeterSuccessBonus = -5.0f;

    [SerializeField]
    private float m_EvaluationMeterLimit = 100.0f;

    [SerializeField]
    private GameObject endScreen;

    private float EvaluationMeter = 0.0f;

    public int FalseCount = 0;
    public int TrueCount = 0;


    InputSystem_Actions m_InputActions = null;

    private bool m_PhoneShown = false;

    public Action<bool> OnTogglePhoneRequested;
    public Action<float, float> OnMeterUpdated;
    public Action<NotificationConsequence> OnNewNotificationRequested;

    public bool IsCharacterIrritated = false;
    public bool IsCharacterTalking = false;
    //public bool IsCharacterWalkOut = false;

    private PostInfo CurrentPost;

    private float VisitorTimer = 0;
    private float SecondsToWait;
    private List<int> AlreadyVisitedIDs = new List<int>();
    private int CurrentMap = 0;
    private Character CurrentlyVisitingCharacter;

    private List<PendingNotification> NotificationQueue = new List <PendingNotification>();

    private HashSet<PostInfo> AlreadyShownPosts = new HashSet<PostInfo>();


    public float timeTillDayEnd;
     


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (m_InputActions == null)
        {
            m_InputActions = new InputSystem_Actions();
            m_InputActions.Player.Enable();

            m_InputActions.Player.TogglePhone.started += TogglePhoneShown;

        }

        StartVisitorTimer();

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

        for (int Index = 0; Index < NotificationQueue.Count; Index++)
        {
            PendingNotification Notification = NotificationQueue[Index];
            if (Time.time - Notification.RequestedTimestamp > Notification.Data.SecondsToWait)
            {
                AddNotification(Notification.Data);
                NotificationQueue.Remove(Notification);
            }
        }

        UpdateMeter(m_EvaluationMeterTickValue);

        if(timeTillDayEnd > 0)
        {
            timeTillDayEnd -= Time.deltaTime;
            Debug.Log(timeTillDayEnd);
            if(timeTillDayEnd<0)
            {
                Debug.Log("KONIEC CZASU"); 
                EndScreen endScreenInstance = Instantiate(endScreen, new Vector3(0,0,0), Quaternion.identity).GetComponent<EndScreen>();
                endScreenInstance.SetParameters(TrueCount, FalseCount, true);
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

    

    public PostInfo GetNextPostInfo()
    {        
        List<PostInfo> ValidPosts = new List<PostInfo>();
        foreach(PostInfo Info in PostData.Data)
        {
            if (CheckConditions(Info.Conditions))
            {
                if (!Info.IsRetriggerable)
                {
                    if (AlreadyShownPosts.Contains(Info))
                    {
                        continue;
                    }
                }
                ValidPosts.Add(Info);
            }
        }
        int PostIndex = UnityEngine.Random.Range(0, ValidPosts.Count);
        if (PostIndex >= 0 && PostIndex < ValidPosts.Count)
        {
            CallPostAppearedEvents(ValidPosts[PostIndex]);
            return ValidPosts[PostIndex];
        }
        return new PostInfo();
    }

    void CallPostAppearedEvents(PostInfo CurrentPost)
    {
        foreach (string Event in CurrentPost.OnPostAppearedEvents)
        {
            AddEvent(Event);
        }
    }

    public void OnPostJudged(TrueOrFalseValue TrueOrFalse, Transform NewsFeedParent, PostInfo CurrentPost)
    {
        AlreadyShownPosts.Add(CurrentPost);
        switch (TrueOrFalse)
        {
            case TrueOrFalseValue.True:
                AddEvent(CurrentPost.OnTrueSelectedEvent.EventToAdd);
                foreach (NotificationConsequence Notification in CurrentPost.OnTrueSelectedEvent.Consequences)
                {
                    EnqueueNotification(Notification);
                }

                break;

            case TrueOrFalseValue.False:
                AddEvent(CurrentPost.OnFalseSelectedEvent.EventToAdd);


                foreach (NotificationConsequence Notification in CurrentPost.OnFalseSelectedEvent.Consequences)
                {
                    EnqueueNotification(Notification);
                }

                break;
        }

        foreach (string Event in CurrentPost.OnPostAppearedEvents)
        {
            RemoveEvent(Event);
        }

        if (TrueOrFalse == CurrentPost.CorrectTrueOrFalse)
        {
            UpdateMeter(m_EvaluationMeterSuccessBonus);
            TrueCount++;
        }
        else
        {
            UpdateMeter(m_EvaluationMeterFailurePenalty);
            FalseCount++;
        }


        Instantiate(NewsFeed, new Vector3(0, 0, 0), NewsFeedParent.rotation, NewsFeedParent);
    }

    private void EnqueueNotification(NotificationConsequence Data)
    {
        PendingNotification notification = new PendingNotification();
        notification.Data = Data;
        notification.RequestedTimestamp = Time.time;

        NotificationQueue.Add(notification);
    }

    private void UpdateMeter(float delta)
    {
        float OldValue = EvaluationMeter / m_EvaluationMeterLimit;
        EvaluationMeter += delta;

        if (OnMeterUpdated != null)
        {
            OnMeterUpdated.Invoke(OldValue, EvaluationMeter / m_EvaluationMeterLimit);
        }

        if (EvaluationMeter >= m_EvaluationMeterLimit)
        {
            Debug.LogError("GAME OVER!!!!!");
            EndScreen endScreenInstance = Instantiate(endScreen, new Vector3(0, 0, 0), Quaternion.identity).GetComponent<EndScreen>();
            endScreenInstance.SetParameters(TrueCount, FalseCount, false);
        }
    }

    void AddEvent(string Event)
    {
        if (Event == string.Empty)
        {
            return;
        }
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
        SecondsToWait = UnityEngine.Random.Range(1, 10);
        IsVisitorTimerActive = true;
    }

    void ChooseNewVisitor()
    {
        List<CharacterInfo> ValidChars = new List<CharacterInfo>();
        foreach(CharacterInfo Visitor in CharacterData.Data)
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
        NewVisitor(ValidChars[CharIndex]);
    }

    void NewVisitor(CharacterInfo Visitor)
    {
        //IsCharacterWalkOut = false;
        GameObject CharacterObject = Instantiate(CharacterRig, new Vector3(0, 0, 0), Quaternion.identity);
        Character CharComp = CharacterObject.GetComponent<Character>();
        if (CharComp != null)
        {
            CharComp.ApplyCharacterData(Visitor);
            CharComp.OnCharacterFinishedTalking += OnCharacterFinishedTalking;
        }
    }

    void OnCharacterFinishedTalking(CharacterInfo Char, bool WasIgnored)
    {
        StartVisitorTimer();
        //IsCharacterWalkOut = true;

        foreach (NotificationConsequence Notification in Char.OnCharacterIgnoredConsequences)
        {
            EnqueueNotification(Notification);
        }

        foreach (string Event in Char.OnEndDialogueEvents)
        {
            AddEvent(Event);
        }
    }

    void TogglePhoneShown(InputAction.CallbackContext context)
    {
        m_PhoneShown = !m_PhoneShown;

        Debug.LogFormat("Toggle phone requested {0}", m_PhoneShown);

        if(OnTogglePhoneRequested != null)
        {
            OnTogglePhoneRequested.Invoke(m_PhoneShown);
        }
    }

    public Sprite GetSpriteOfMap()
    {
        if (MapData.Data.Length == 0)
        {
            return null;
        }

        MapData Info = MapData.Data[CurrentMap];

        CurrentMap++;
        if (CurrentMap >= MapData.Data.Length)
        {
            CurrentMap = 0;
        }

        foreach (ConditionalImages Condition in Info.ConditionalData)
        {
            if (!CheckConditions(Condition.Conditions))
            {
                continue;
            }

           return Condition.Image;
        }
        return Info.DefaultSprite;
    }

    void AddNotification(NotificationConsequence Notification)
    {
        OnNewNotificationRequested.Invoke(Notification);
    }

    
}



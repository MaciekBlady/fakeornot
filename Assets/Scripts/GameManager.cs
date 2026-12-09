using UnityEngine;

public class GameManager : ASingleton<GameManager>
{
    [SerializeField]
    private ScriptablePostData PostDataAsset;

    [SerializeField]
    public string[] Events;

    private ScriptablePostData PostData;

    private PostInfo CurrentPost;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PostData = ScriptableObject.CreateInstance<ScriptablePostData>();
    }

    // Update is called once per frame
    void Update()
    {
        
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
}



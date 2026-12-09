using UnityEngine;

public class GameManager : ASingleton<GameManager>
{
    [SerializeField]
    private ScriptablePostData PostDataAsset;

    private ScriptablePostData PostData;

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
    }
}



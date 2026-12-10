using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.VFX;

public class NewsFeed : MonoBehaviour
{
    [SerializeField] float EntryAnimationTime = 0.5f;
    [SerializeField] float ExitAnimationTime = 0.5f;

    [SerializeField] float StartingOffset = 500.0f;
    [SerializeField] Button ButtonFake;
    [SerializeField] Button ButtonReal;

    [SerializeField] TextMeshProUGUI TextLikes;
    [SerializeField] TextMeshProUGUI TextComments;
    [SerializeField] TextMeshProUGUI TextShares;

    [SerializeField] TextMeshProUGUI TextHeader;
    [SerializeField] TextMeshProUGUI PostText;

    [SerializeField] Image PostImage;
    [SerializeField] AudioClip WhooshFake;
    [SerializeField] AudioClip WhooshReal;
    private AudioSource AudioPlayer;

    public int LikesPerSecond = 15;
    public int CommentsPerSecond = 5;
    public int SharesPerSecond = 2;
    public string PostTitle;
    public string PostContent;
    public Sprite PostSprite;

    float EntryTimer = 0.0f;
    float ExitTimer = 0.0f;
    float ExitDirection = 1.0f;
    bool DestinedForFake = false;
    bool DestinedForReal = false;

    int NumLikes = 0;
    int NumComments = 0;
    int NumShares = 0;

    PostInfo Post;

    float CooldownTimerLikes = 0.0f;
    float CooldownTimerComments = 0.0f;
    float CooldownTimerShares = 0.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Post = GameManager.Instance.GetNextPostInfo();

        LikesPerSecond = Post.LikesPerSecond;
        CommentsPerSecond = Post.CommentsPerSecond;
        SharesPerSecond = Post.SharesPerSecond;
        PostTitle = Post.PostTitle;
        PostContent = Post.PostText;
        PostSprite = Post.PostPhoto;

        TextHeader.text = PostTitle;
        PostText.text = PostContent;
        PostImage.sprite = PostSprite;

        EntryTimer = EntryAnimationTime;
        ExitTimer = 0.0f;

        ButtonFake.onClick.AddListener(OnFake);
        ButtonReal.onClick.AddListener(OnReal);

        AudioPlayer = gameObject.GetComponent<AudioSource>();
    }


    // tween function (input 0..1) that bounces a bit and settles at 1
    float EaseOutBounce(float x)
    {
        float n1 = 7.5625f;
        float d1 = 2.75f;
        if (x < 1 / d1)
        {
            return n1 * x * x;
        }
        else if (x < 2 / d1)
        {
            return n1 * (x -= 1.5f / d1) * x + 0.75f;
        }
        else if (x < 2.5 / d1)
        {
            return n1 * (x -= 2.25f / d1) * x + 0.9375f;
        }
        else
        {
            return n1 * (x -= 2.625f / d1) * x + 0.984375f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        // randomly grow the number of likes, comments, and shares
        if (CooldownTimerLikes > 0.0f)
        {
            CooldownTimerLikes -= Time.deltaTime;
        }
        else
        {
            float LikesFrequency = 1.0f / Mathf.Max(LikesPerSecond, 1);
            CooldownTimerLikes = Random.Range(LikesFrequency * 0.5f, LikesFrequency * 1.5f);
            NumLikes++;
            TextLikes.text = NumLikes.ToString();
        }

        if (CooldownTimerComments > 0.0f)
        {
            CooldownTimerComments -= Time.deltaTime;
        }
        else
        {
            float CommentsFrequency = 1.0f / Mathf.Max(CommentsPerSecond, 1);
            CooldownTimerComments = Random.Range(CommentsFrequency * 0.5f, CommentsFrequency * 1.5f);
            NumComments++;
            TextComments.text = NumComments.ToString();
        }

        if (CooldownTimerShares > 0.0f)
        {
            CooldownTimerShares -= Time.deltaTime;
        }
        else
        {
            float SharesFrequency = 1.0f / Mathf.Max(SharesPerSecond, 1);
            CooldownTimerShares = Random.Range(SharesFrequency * 0.5f, SharesFrequency * 1.5f);
            NumShares++;
            TextShares.text = NumShares.ToString();
        }

        if (EntryTimer > 0.0f)
        {
            EntryTimer -= Time.deltaTime;
            float t = Mathf.Clamp01(EntryTimer / EntryAnimationTime);

            // slide from top
            gameObject.transform.localPosition = new Vector3(0, Mathf.Lerp(StartingOffset, 0, EaseOutBounce(1.0f - t)), 0);
        }

        if (ExitTimer > 0.0f)
        {
            ExitTimer -= Time.deltaTime;
            float t = Mathf.Clamp01(ExitTimer / ExitAnimationTime);
            // slide to top
            gameObject.transform.localPosition = new Vector3(Mathf.Lerp(0, StartingOffset * ExitDirection, EaseOutBounce(1.0f - t)), 0, 0);
        }
        else
        {
            // send message depending on which button was clicked and destroy
            if (DestinedForFake)
            {
                Destroy(gameObject);
            }
            else if (DestinedForReal)
            {
                Destroy(gameObject);
            }
        }
    }

    void OnFake()
    {
        GameManager.Instance.OnPostJudged(TrueOrFalseValue.False, transform.parent, Post);
        ExitTimer = ExitAnimationTime;
        ExitDirection = -1.0f;
        DestinedForFake = true;
        if (AudioPlayer != null)
        {
            AudioPlayer.pitch = UnityEngine.Random.Range(0.9f, 1.1f);
            AudioPlayer.PlayOneShot(WhooshFake);
        }
    }

    void OnReal()
    {
        GameManager.Instance.OnPostJudged(TrueOrFalseValue.True, transform.parent, Post);
        ExitTimer = ExitAnimationTime;
        ExitDirection = 1.0f;
        DestinedForReal = true;
        if (AudioPlayer != null)
        {
            AudioPlayer.pitch = UnityEngine.Random.Range(0.9f, 1.1f);
            AudioPlayer.PlayOneShot(WhooshReal);
        }
    }
}

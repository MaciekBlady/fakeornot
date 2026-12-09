using UnityEngine;
using UnityEngine.UI;

public class NewsFeed : MonoBehaviour
{
    [SerializeField] float EntryAnimationTime = 0.5f;
    [SerializeField] float ExitAnimationTime = 0.5f;

    [SerializeField] float StartingOffset = 500.0f;
    [SerializeField] Button ButtonFake;
    [SerializeField] Button ButtonReal;

    float EntryTimer = 0.0f;
    float ExitTimer = 0.0f;
    float ExitDirection = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EntryTimer = EntryAnimationTime;
        ExitTimer = 0.0f;

        ButtonFake.onClick.AddListener(OnFake);
        ButtonReal.onClick.AddListener(OnReal);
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
    }

    void OnFake()
    {
        ExitTimer = ExitAnimationTime;
        ExitDirection = -1.0f;
    }

    void OnReal()
    {
        ExitTimer = ExitAnimationTime;
        ExitDirection = 1.0f;
    }
}

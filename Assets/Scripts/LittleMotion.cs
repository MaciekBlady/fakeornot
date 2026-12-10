using UnityEngine;

public class LittleMotion : MonoBehaviour
{
    float Speed = 1.0f;
    float AngleSpread = 15.0f;
    float AnglePhase = 1.0f;
    float PositionSpread = 0.1f;
    float PositionPhase = 1.0f;

    public float Strength = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Speed = Random.Range(5.5f, 8.5f);

        AngleSpread = Random.Range(5.0f, 5.0f) * Strength;
        PositionSpread = Random.Range(2.0f, 10.0f) * Strength;

        AnglePhase = Random.Range(0.0f, 2.0f * Mathf.PI);
        PositionPhase = Random.Range(0.0f, 2.0f * Mathf.PI);
    }

    // Update is called once per frame
    void Update()
    {
        gameObject.transform.localRotation = Quaternion.Euler(
            Mathf.Sin(Time.time * Speed + AnglePhase) * AngleSpread,
            Mathf.Cos(Time.time * Speed + AnglePhase) * AngleSpread,
            gameObject.transform.localRotation.eulerAngles.z
        );

        // positional motion on circle
        gameObject.transform.localPosition = new Vector3(
            Mathf.Sin(Time.time * Speed + PositionPhase) * PositionSpread,
            Mathf.Cos(Time.time * Speed + PositionPhase) * PositionSpread,
            gameObject.transform.localPosition.z
        );
    }
}

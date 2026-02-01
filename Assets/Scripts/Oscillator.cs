using UnityEngine;

public class Oscillator : MonoBehaviour
{
    [SerializeField] float speed = 0f;
    [SerializeField] Vector3 movementVec;
    [SerializeField] float delay = 0f;

    Vector3 startPos;
    Vector3 endPos;
    float movementFactor = 0f;

    void Start()
    {
        startPos = transform.position;
        endPos = startPos + movementVec;
    }

    void Update()
    {
        float timeOffset = (Time.time - delay) * speed;

        timeOffset = Mathf.Max(0f, timeOffset);

        movementFactor = Mathf.PingPong(timeOffset, 1f);
        transform.position = Vector3.Lerp(startPos, endPos, movementFactor);
    }
}

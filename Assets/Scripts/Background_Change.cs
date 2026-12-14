using UnityEngine;

public class BackgroundColorChanger : MonoBehaviour
{
    [SerializeField] private Color startColor = Color.blue;
    [SerializeField] private Color endColor = Color.red;
    [SerializeField] private float transitionTime = 10f;

    private Camera cam;
    private float timer;

    void Start()
    {
        cam = GetComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = startColor;
    }

    void Update()
    {
        timer += Time.deltaTime;

        float t = Mathf.PingPong(timer / transitionTime, 1f);

        cam.backgroundColor = Color.Lerp(startColor, endColor, t);
    }
}
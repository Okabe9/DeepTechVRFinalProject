using UnityEngine;
using UnityEngine.Video;

public class SlideManager : MonoBehaviour
{
    VideoPlayer vp;
    // Start is called once be:wa
    // fore the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vp = GetComponent<VideoPlayer>();
        vp.Stop();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            vp.Play();
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            vp.Pause();

        }


    }
}

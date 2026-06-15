using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoPlayerManager : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    //[SerializeField] private List<VideoClip> allClips = new List<VideoClip>();
    [SerializeField] private VideoClip idleVideoClip;
    [SerializeField] private VideoClip interactVideoClip;
    [SerializeField] private Button interactButton;

    private int currentVideoIndex = 0;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow)) NextVideo();
        if (Input.GetKeyDown(KeyCode.LeftArrow)) PreviousVideo();
    }

    public void NextVideo()
    {
        //videoPlayer.Stop();
        //currentVideoIndex++;
        //if (currentVideoIndex >= allClips.Count) currentVideoIndex = 0;
        //videoPlayer.clip = allClips[currentVideoIndex];
        //videoPlayer.Play();
    }

    public void PreviousVideo()
    {
        //videoPlayer.Stop();
        //currentVideoIndex--;
        //if (currentVideoIndex < 0) currentVideoIndex = allClips.Count - 1;
        //videoPlayer.clip = allClips[currentVideoIndex];
        //videoPlayer.Play();
    }

    public void SwitchVideo()
    {
        Debug.Log("Waiting video until reach end frame...");
        interactButton.gameObject.SetActive(false);
        videoPlayer.loopPointReached += SubscribeSwitchVideo;
    }

    private void SubscribeSwitchVideo(VideoPlayer source)
    {
        Debug.Log("End frame reached! Switching to interact...");
        videoPlayer.Stop();
        videoPlayer.clip = interactVideoClip;
        videoPlayer.Play();
        StartCoroutine(SwitchBackToIdle());
    }

    IEnumerator SwitchBackToIdle()
    {
        videoPlayer.loopPointReached -= SubscribeSwitchVideo;
        yield return new WaitForSeconds((float)interactVideoClip.length);
        Debug.Log("Switching back to idle");
        interactButton.gameObject.SetActive(true);
        videoPlayer.Stop();
        videoPlayer.clip = idleVideoClip;
        videoPlayer.Play();
    }


}

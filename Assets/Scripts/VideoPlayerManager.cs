using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class VideoPlayerManager : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private List<VideoClip> allClips = new List<VideoClip>();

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
        videoPlayer.Stop();
        currentVideoIndex++;
        if (currentVideoIndex >= allClips.Count) currentVideoIndex = 0;
        videoPlayer.clip = allClips[currentVideoIndex];
        videoPlayer.Play();
    }

    public void PreviousVideo()
    {
        videoPlayer.Stop();
        currentVideoIndex--;
        if (currentVideoIndex < 0) currentVideoIndex = allClips.Count - 1;
        videoPlayer.clip = allClips[currentVideoIndex];
        videoPlayer.Play();
    }

}

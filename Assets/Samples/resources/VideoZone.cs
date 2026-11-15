using UnityEngine;
using UnityEngine.Video;

/// Put this on an empty object that has a Box Collider (Is Trigger = ON) next to the chair.
/// Player enters the zone: the video plays.
/// Player leaves the zone: the video pauses (or restarts next time, if you tick Restart On Enter).
public class VideoZone : MonoBehaviour
{
    [Tooltip("The Video Player that shows the video on the screen.")]
    public VideoPlayer videoPlayer;

    [Tooltip("Optional: background music to pause while the video is playing.")]
    public AudioSource backgroundMusic;

    [Tooltip("Tick this to restart the video from the beginning every time the player enters.")]
    public bool restartOnEnter = false;

    int collidersInside;   // the rig can have several colliders, so we count them

    void Start()
    {
        if (videoPlayer != null) videoPlayer.Prepare();   // loads the video so it starts without lag
    }

    void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other)) return;

        collidersInside++;
        if (collidersInside != 1) return;   // player was already inside

        if (backgroundMusic != null) backgroundMusic.Pause();

        if (videoPlayer != null)
        {
            if (restartOnEnter) videoPlayer.Stop();
            videoPlayer.Play();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!IsPlayer(other)) return;

        collidersInside = Mathf.Max(0, collidersInside - 1);
        if (collidersInside != 0) return;   // still inside with another collider

        if (videoPlayer != null) videoPlayer.Pause();
        if (backgroundMusic != null) backgroundMusic.UnPause();
    }

    // The XR Origin (XR Rig) has a CharacterController on its root, so we use that to recognise the player.
    bool IsPlayer(Collider other)
    {
        return other.GetComponentInParent<CharacterController>() != null;
    }
}

using UnityEngine;

public class ButtonPlayMusic : MonoBehaviour
{
    public AudioSource Clip;

    public void StartMusic()
    {
        if (Clip != null && !Clip.isPlaying)
        {
            Clip.Play();
        }
        else
        {
            Clip.Stop();
        }
    }
}

using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class FlappyAudio : MonoBehaviour
{
    [Header("Arrastra los WAV del kit limpio")]
    [SerializeField] private AudioClip flapClip;
    [SerializeField] private AudioClip pointClip;
    [SerializeField] private AudioClip hitClip;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
    }

    public void PlayFlap()
    {
        PlayClip(flapClip);
    }

    public void PlayPoint()
    {
        PlayClip(pointClip);
    }

    public void PlayHit()
    {
        PlayClip(hitClip);
    }

    private void PlayClip(AudioClip clip)
    {
        if (clip == null)
            return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(clip);
            return;
        }

        source.PlayOneShot(clip);
    }
}

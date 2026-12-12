using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MenuMusic : MonoBehaviour
{
    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        if (source && !source.isPlaying)
            source.Play();
    }

    private void OnDisable()
    {
        if (source && source.isPlaying)
            source.Stop();
    }
}

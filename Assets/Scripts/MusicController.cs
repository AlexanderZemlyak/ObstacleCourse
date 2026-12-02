using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicController : MonoBehaviour
{

    public AudioClip clip;

    [Range(0f, 1f)]
    public float volume = 0.5f;

    AudioSource m_Source;

    public float Volume => volume;

    void Awake()
    {
        m_Source = GetComponent<AudioSource>();

        m_Source.clip = clip;
        m_Source.loop = true;
        m_Source.playOnAwake = false;
        m_Source.spatialBlend = 0f;
        m_Source.volume = volume;
        m_Source.Play();
    }

    public void SetVolume(float value)
    {
        volume = Mathf.Clamp01(value);
        if (m_Source != null)
            m_Source.volume = volume;
    }
}

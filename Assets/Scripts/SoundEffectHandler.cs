using UnityEngine;
using System.Collections.Generic;

public class SoundEffectHandler : MonoBehaviour
{
    [SerializeField]
    private List<AudioClip> m_generators;  

    [SerializeField]
    private Vector2 m_minMaxPitch;

    private AudioSource m_audioSource;

    private void Awake()
    {
        m_audioSource = GetComponent<AudioSource>();
    }

    public void Play()
    {
        if (m_generators == null || m_generators.Count == 0)
            return;
        int index = Random.Range(0, m_generators.Count);
        AudioClip clip = m_generators[index];
        m_audioSource.clip = clip;
        m_audioSource.pitch = Random.Range(m_minMaxPitch.x, m_minMaxPitch.y);
        m_audioSource.Play();
    }
}
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

[Serializable]
public sealed class SoundEntry
{
    [SerializeField] private SoundId m_Id;
    [SerializeField] private List<AudioClip> m_Clips;
    [SerializeField, Range(0f, 1f)] private float m_Volume = 1.0f;

    public SoundId Id => m_Id;
    public List<AudioClip> Clips => m_Clips;
    public float Volume => m_Volume;
}

[CreateAssetMenu(fileName = "AudioDatabase", menuName = "___OdkrecTo/AudioDatabase")]
public sealed class AudioDatabase : ScriptableObject
{
    [Header("UI")]
    [SerializeField] private AudioMixerGroup m_UIMixer;
    [SerializeField] private SoundEntry[] m_UI = new SoundEntry[0];

    [Header("Gameplay")]
    [SerializeField] private AudioMixerGroup m_GameplayMixer;
    [SerializeField] private SoundEntry[] m_Gameplay = new SoundEntry[0];

    [Header("Dialogs")]
    [SerializeField] private AudioMixerGroup m_DialogsMixer;
    [SerializeField] private SoundEntry[] m_Dialogs = new SoundEntry[0];

    [Header("Music (looping)")]
    [SerializeField] private AudioMixerGroup m_MusicMixer;
    [SerializeField] private SoundEntry[] m_Music = new SoundEntry[0];

    public IReadOnlyList<SoundEntry> UI => m_UI;
    public IReadOnlyList<SoundEntry> Gameplay => m_Gameplay;
    public IReadOnlyList<SoundEntry> Dialogs => m_Dialogs;
    public IReadOnlyList<SoundEntry> Music => m_Music;
    public AudioMixerGroup UIMixer => m_UIMixer;
    public AudioMixerGroup GameplayMixer => m_GameplayMixer;
    public AudioMixerGroup DialogsMixer => m_DialogsMixer;
    public AudioMixerGroup MusicMixer => m_MusicMixer;
}

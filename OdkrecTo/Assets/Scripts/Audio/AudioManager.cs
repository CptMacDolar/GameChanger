using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioDatabase m_Database;
    private readonly Dictionary<SoundId, RegisteredSound> m_Sounds = new Dictionary<SoundId, RegisteredSound>();
    private AudioSource m_UISource;
    private AudioSource m_GameplaySource;
    private AudioSource m_DialogsSource;
    private AudioSource m_MusicSource;

    private struct RegisteredSound
    {
        public SoundEntry m_Entry;
        public AudioSource m_Source;
        public bool m_ReplaceCurrent;
    }

    private void Awake()
    {
        if (transform.parent == null)
        {
            DontDestroyOnLoad(gameObject);
        }

        if (m_Database == null)
        {
            m_Database = Resources.Load<AudioDatabase>("Audio/AudioDatabase");
        }

        if (m_Database == null)
        {
            Debug.LogError("Missing Assets/Resources/Audio/AudioDatabase.asset. Assign an AudioDatabase to AudioManager.", this);
            return;
        }

        m_UISource = CreateSource("UI", m_Database.UIMixer, false);
        m_GameplaySource = CreateSource("Gameplay", m_Database.GameplayMixer, false);
        m_DialogsSource = CreateSource("Dialogs", m_Database.DialogsMixer, false);
        m_MusicSource = CreateSource("Music", m_Database.MusicMixer, true);

        Register(m_Database.UI, m_UISource, false);
        Register(m_Database.Gameplay, m_GameplaySource, false);
        Register(m_Database.Dialogs, m_DialogsSource, true);
        Register(m_Database.Music, m_MusicSource, true);
    }

    public void Play(SoundId sound_id)
    {
        if (!m_Sounds.TryGetValue(sound_id, out RegisteredSound registered_sound))
        {
            Debug.LogWarning($"Sound '{sound_id}' is not registered in AudioDatabase.", this);
            return;
        }

        if (registered_sound.m_Entry.Clips.Count == 0)
        {
            Debug.LogWarning($"Sound '{sound_id}' has no AudioClips.", m_Database);
            return;
        }

        float sound_volume = Mathf.Clamp01(registered_sound.m_Entry.Volume);
        if (registered_sound.m_ReplaceCurrent)
        {
            registered_sound.m_Source.Stop();
            var clip = registered_sound.m_Entry.Clips[Random.Range(0, registered_sound.m_Entry.Clips.Count)];
            registered_sound.m_Source.clip = clip;
            registered_sound.m_Source.volume = sound_volume;
            registered_sound.m_Source.Play();
        }
        else
        {
            var clip = registered_sound.m_Entry.Clips[Random.Range(0, registered_sound.m_Entry.Clips.Count)];
            registered_sound.m_Source.PlayOneShot(clip, sound_volume);
        }
    }

    public void StopDialog() => m_DialogsSource?.Stop();
    public void StopMusic() => m_MusicSource?.Stop();

    public void StopAll()
    {
        m_UISource?.Stop();
        m_GameplaySource?.Stop();
        StopDialog();
        StopMusic();
    }

    private AudioSource CreateSource(string source_name, UnityEngine.Audio.AudioMixerGroup mixer_group, bool is_looping)
    {
        GameObject source_object = new GameObject(source_name);
        source_object.transform.SetParent(transform, false);
        AudioSource audio_source = source_object.AddComponent<AudioSource>();
        audio_source.playOnAwake = false;
        audio_source.spatialBlend = 0f;
        audio_source.loop = is_looping;
        audio_source.outputAudioMixerGroup = mixer_group;
        return audio_source;
    }

    private void Register(IReadOnlyList<SoundEntry> sound_entries, AudioSource audio_source, bool replace_current)
    {
        if (sound_entries == null)
            return;

        foreach (SoundEntry sound_entry in sound_entries)
        {
            if (sound_entry == null || sound_entry.Id == SoundId.None)
            {
                Debug.LogWarning($"Empty sound entry in section '{audio_source.name}'.", m_Database);
                continue;
            }

            if (m_Sounds.ContainsKey(sound_entry.Id))
            {
                Debug.LogError($"Duplicate SoundId '{sound_entry.Id}'. Keeping the first entry.", m_Database);
                continue;
            }

            m_Sounds.Add(sound_entry.Id, new RegisteredSound
            {
                m_Entry = sound_entry,
                m_Source = audio_source,
                m_ReplaceCurrent = replace_current
            });
            
            if (sound_entry.Clips.Count == 0)
            {
                Debug.LogWarning($"Sound '{sound_entry.Id}' has no AudioClips.", m_Database);
            }
        }
    }
}

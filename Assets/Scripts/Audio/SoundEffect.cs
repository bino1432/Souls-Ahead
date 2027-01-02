using System;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>A sound of the game with its volume. Every place that plays it uses the same settings.</summary>
[CreateAssetMenu(menuName = "Souls Ahead/Sound Effect")]
public class SoundEffect : ScriptableObject
{
    const int MaxVoices = 16;
    const float SameMoment = 0.04f;

    [SerializeField, Tooltip("With more than one, each play picks one at random.")]
    AudioClip[] clips;
    [SerializeField, Range(0f, 1f)] float volume = 0.5f;
    [SerializeField, Range(0f, 0.3f), Tooltip("How much the pitch changes each time, so repeated sounds don't feel the same.")]
    float pitchVariation = 0.06f;

    // Each sound needs its own AudioSource, because the pitch belongs to the source.
    static AudioSource[] voices;

    [NonSerialized] float lastPlayed = float.NegativeInfinity;

    public void Play(float volumeScale = 1f)
    {
        // Several copies at the same moment would only be one very loud sound.
        if (Mathf.Abs(Time.unscaledTime - lastPlayed) < SameMoment) return;
        lastPlayed = Time.unscaledTime;

        AudioSource voice = FreeVoice();
        voice.clip = clips[Random.Range(0, clips.Length)];
        voice.volume = volume * volumeScale;
        voice.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        voice.Play();
    }

    static AudioSource FreeVoice()
    {
        // They are destroyed with the scene.
        if (voices == null || voices[0] == null) CreateVoices();

        AudioSource nearestToEnd = voices[0];
        foreach (AudioSource voice in voices)
        {
            if (!voice.isPlaying) return voice;
            if (SecondsLeft(voice) < SecondsLeft(nearestToEnd)) nearestToEnd = voice;
        }
        return nearestToEnd;
    }

    static float SecondsLeft(AudioSource voice) => voice.clip.length - voice.time;

    static void CreateVoices()
    {
        var parent = new GameObject("Sound Effects");
        voices = new AudioSource[MaxVoices];
        for (int i = 0; i < voices.Length; i++)
        {
            voices[i] = parent.AddComponent<AudioSource>();
            voices[i].playOnAwake = false;
        }
    }
}

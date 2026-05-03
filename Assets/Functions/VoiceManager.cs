using UnityEngine;

/// <summary>
/// Plays optional per-step narration. Assign clips in the inspector in the same order as
/// CameraSwitcher / UmrahCameraSwitcher step indices (missing clips are skipped).
/// </summary>
public class VoiceGuidance : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;

    [Tooltip("Played when a step has no clip assigned in the arrays below.")]
    public AudioClip defaultNarrationClip;

    [Tooltip("Indices match Hajj CameraSwitcher: shower, ihram, makkah, kabba, maqam, sai, praying, mina, arafat, muzdalifah, rami, qurbani, halq.")]
    public AudioClip[] hajjStepVoices = new AudioClip[13];

    [Tooltip("Indices match UmrahCameraSwitcher: shower, ihram, makkah, kabba, maqam, sai, halq.")]
    public AudioClip[] umrahStepVoices = new AudioClip[7];

    public void PlayHajjStep(int stepIndex)
    {
        PlayFromArray(hajjStepVoices, stepIndex);
    }

    public void PlayUmrahStep(int stepIndex)
    {
        PlayFromArray(umrahStepVoices, stepIndex);
    }

    public void StopVoice()
    {
        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();
    }

    void PlayFromArray(AudioClip[] clips, int index)
    {
        if (audioSource == null || clips == null || index < 0 || index >= clips.Length)
            return;

        AudioClip clip = clips[index];
        if (clip == null)
            clip = defaultNarrationClip;
        if (clip == null)
            return;

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.Play();
    }
}

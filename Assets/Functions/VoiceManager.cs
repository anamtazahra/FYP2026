using UnityEngine;

public class VoiceGuidance : MonoBehaviour
{
    [Header("Audio Source")]
    public AudioSource audioSource;

    [Header("Step Voices")]
    public AudioClip ihramVoice;
    public AudioClip tawafVoice;
    public AudioClip saiVoice;
    public AudioClip maqamVoice;
    public AudioClip halqVoice;

    private int currentStep = 0;

    

    // NEXT
    public void NextVoice()
    {
        if (currentStep < 4)
        {
            currentStep++;
            PlayCurrentVoice();
        }
    }

    // PREVIOUS
    public void PreviousVoice()
    {
        if (currentStep > 0)
        {
            currentStep--;
            PlayCurrentVoice();
        }
    }

    // PLAY CURRENT STEP VOICE
    void PlayCurrentVoice()
    {
        audioSource.Stop();

        switch (currentStep)
        {
            case 0:
                audioSource.clip = ihramVoice;
                break;

            case 1:
                audioSource.clip = tawafVoice;
                break;

            case 2:
                audioSource.clip = saiVoice;
                break;

            case 3:
                audioSource.clip = maqamVoice;
                break;

            case 4:
                audioSource.clip = halqVoice;
                break;
        }

        audioSource.Play();
    }

    // DIRECT PLAY FUNCTIONS

    public void PlayIhramVoice()
    {
        currentStep = 0;
        PlayCurrentVoice();
    }

    public void PlayTawafVoice()
    {
        currentStep = 1;
        PlayCurrentVoice();
    }

    public void PlaySaiVoice()
    {
        currentStep = 2;
        PlayCurrentVoice();
    }

    public void PlayMaqamVoice()
    {
        currentStep = 3;
        PlayCurrentVoice();
    }

    public void PlayHalqVoice()
    {
        currentStep = 4;
        PlayCurrentVoice();
    }
}
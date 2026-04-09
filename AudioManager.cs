// Audio & Settings Logic (AudioManager.cs):
// This covers the Settings (Music/Sound) and prepares for the Footstep logic.

using UnityEngine;
using UnityEngine.Audio; // Required for Mixer

public class AudioManager : MonoBehaviour
{
    public AudioMixer masterMixer;

    // Story: Adjust Music/SFX settings
    public void SetMusicVolume(float volume)
    {
        masterMixer.SetFloat("MusicVol", volume);
    }

    public void SetSFXVolume(float volume)
    {
        masterMixer.SetFloat("SFXVol", volume);
    }

    // Story: Audio Cues (Damage/Death)
    public void PlaySoundEffect(AudioClip clip)
    {
        AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);
    }
}
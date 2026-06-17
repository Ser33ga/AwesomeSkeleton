using UnityEngine;
using VContainer;

public class AudioPort
{
    [Inject] IAudioManager audioManager;
    public void SetMixerGroupVolume(string group,float value)
    {
        audioManager.SetMixerGroupVolume(group,value);
    }
    public void AddAudioSourceToMixerGroup(AudioSource audioSource, string value)
    {
        audioManager.AddAudioSourceToMixerGroup(audioSource,value);    
    }
}
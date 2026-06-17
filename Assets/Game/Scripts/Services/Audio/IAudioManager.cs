using UnityEngine;
public interface IAudioManager
{
    public abstract void SetMixerGroupVolume(string group,float value);
    public abstract void AddAudioSourceToMixerGroup(AudioSource audioSource, string value);
}
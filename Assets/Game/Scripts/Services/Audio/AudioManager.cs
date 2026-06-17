using UnityEngine.Audio;
using UnityEngine;
using VContainer;
public class AudioManager : IAudioManager
{
    [Inject] private AudioMixer audioMixer;
    public void SetMixerGroupVolume(string group,float value)
    {
        float dB = ConvertLinearToDecibels(value);
        audioMixer.SetFloat(group,dB);
    }
    private float ConvertLinearToDecibels(float linear)
    {
        linear = Mathf.Clamp01(linear);
        
        if (linear <= 0.0001f)
            return -80;
        
        return Mathf.Log10(linear) * 20f;
    }
    public void AddAudioSourceToMixerGroup(AudioSource audioSource, string value)
    {
        audioSource.outputAudioMixerGroup=audioMixer.FindMatchingGroups(value)[0];
    }
}
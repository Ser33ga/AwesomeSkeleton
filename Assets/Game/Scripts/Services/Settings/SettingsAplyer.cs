using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using VContainer;

public class SettingsAplyer
{
    [Inject] AudioPort audioPort;
    public Dictionary<SettingsData.ScreenResolution, Vector2Int> ResolutionTable = new()
    {
        {SettingsData.ScreenResolution._640x480,   new Vector2Int(640, 480) },
        {SettingsData.ScreenResolution._800x600,   new Vector2Int(800, 600) },
        {SettingsData.ScreenResolution._1024x768,  new Vector2Int(1024, 768) },
        {SettingsData.ScreenResolution._1280x720,  new Vector2Int(1280, 720) },
        {SettingsData.ScreenResolution._1920x1080, new Vector2Int(1920, 1080) },
        {SettingsData.ScreenResolution._2560x1440, new Vector2Int(2560, 1440) },
        {SettingsData.ScreenResolution._3840x2160, new Vector2Int(3840, 2160) },
    };
    public Dictionary<SettingsData.ScreenMode, FullScreenMode> ScreenModeTable = new()
    {
        {SettingsData.ScreenMode.ExclusiveFullScreen,  FullScreenMode.ExclusiveFullScreen},
        {SettingsData.ScreenMode.FullScreenWindow, FullScreenMode.FullScreenWindow},
        {SettingsData.ScreenMode.MaximizedWindow, FullScreenMode.MaximizedWindow},
        {SettingsData.ScreenMode.Windowed, FullScreenMode.Windowed},
    };
    public void ApplySettingsDataSound(SoundsSettingsData soundsSettingsData)
    {
        
    }
    public void ApplySettingsDataScreen(ScreenSettingsData screenSettingsData)
    {
        
    }
    public void ApplySettingsData(SettingsData data)
    {
        audioPort.SetMixerGroupVolume("Music", data.musicVolume);
        audioPort.SetMixerGroupVolume("SFX", data.SFXVolume);
        audioPort.SetMixerGroupVolume("Master", data.masterVolume);

        if (data.verticalSynchronisationOn)
        {
            QualitySettings.vSyncCount =1;
        }
        else
        {
            QualitySettings.vSyncCount =0;
        }
        if (data.verticalSynchronisationOn)
        {
            Application.targetFrameRate=-1;
        } else
        {
            Application.targetFrameRate = data.targetFrameRate;
        }
        Vector2Int resolution=ResolutionTable[data.resolution];
        Screen.SetResolution(resolution.x,resolution.y,ScreenModeTable[data.screenMode]);
    }
}
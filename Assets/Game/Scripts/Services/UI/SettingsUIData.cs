using UnityEngine;
[System.Serializable]
public class SettingUIData
{
    //screen settings
    public enum ScreenMode
    {
        ExclusiveFullScreen,  
        FullScreenWindow,     
        MaximizedWindow,      
        Windowed 
    }
    public int targetFrameRate;
    public bool verticalSynchronisationOn; 
    public enum ScreenResolution
    {
        _640x480,
        _800x600,
        _1024x768,
        _1280x720,
        _1920x1080,
        _2560x1440,
        _3840x2160
    }
    public ScreenResolution resolution;
    public ScreenMode screenMode;
    //sounds settings
    public float masterVolume;
    public float musicVolume;
    public float SFXVolume;
}
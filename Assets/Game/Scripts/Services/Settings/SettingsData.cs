using System.Runtime.CompilerServices;
using Unity.Properties;
using UnityEngine.UIElements;
using System;
public class SettingsData:ISavable,INotifyBindablePropertyChanged
{
    public SettingsData()
    {
        _idSaveObj="MainSettings";
        _idSaveGroupObj="Settings";
    }
    public string idSaveObj{get => _idSaveObj;
    set => _idSaveObj = value;}
    public string idSaveGroupObj{get => _idSaveGroupObj;
    set => _idSaveGroupObj = value;}
    public string _idSaveObj="MainSettings";
    public string _idSaveGroupObj="Settings";
    public event EventHandler<BindablePropertyChangedEventArgs> propertyChanged;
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
    [CreateProperty]
    public float MasterVolume
    {
        get => masterVolume;
        set
        {
            masterVolume = value;
            Notify();
        }
    }
    private void Notify([CallerMemberName] string propertyName = "")
    {
        propertyChanged?.Invoke(this, new BindablePropertyChangedEventArgs(propertyName));
    }
}
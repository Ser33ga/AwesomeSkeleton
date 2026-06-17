using System;
public interface IUIInputChannel
{
    public event Action UITest;
}
public interface IGameInputChannel
{
    public event Action GameTest;
}
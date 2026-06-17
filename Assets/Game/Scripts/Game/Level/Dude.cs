using UnityEngine;

public class Dude:MonoBehaviour,IPushable,IBlowable,IElementAffectable,ISpikeable
{
    public virtual void GetPush()
    {
        Debug.Log("Pushed");
    }
    public virtual void GetBlow()
    {
        Debug.Log("Blowed");
    }
    public virtual void GetSpike()
    {
        Debug.Log("Spiked");
    }
    public virtual void GetAffect(Elements el)
    {
        Debug.Log("affected");
    }
}
public class SwitchBlock : Block
{
    public string id;
    public bool isTurned;
    public bool TurnBlock()
    {
        if (isTurned)
        {
            isTurned=false;
            DisableFromSwitch();
        } else
        {
            isTurned=true;
            EnableFromSwitch();
        }
        return isTurned;
    }
    public void EnableFromSwitch()
    {
        isSource=true;
        hasEnergy=true;
    }
    public void DisableFromSwitch()
    {
        isSource=false;
        hasEnergy=false;
    }
}
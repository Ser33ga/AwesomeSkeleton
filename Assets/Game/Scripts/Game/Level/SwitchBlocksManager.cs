using System.Collections.Generic;

public class SwitchBlocksManager
{
    public List<SwitchBlock> switchBlocks;
    public List<SwitcherEnergy> switcherEnergies;
    public SwitchBlock block;
    public void LinkBlockToSwitcher()
    {
        foreach(SwitcherEnergy switcher in switcherEnergies)
        {
            switcher.Clicked += () =>TurnBlock(switcher.id);
        }
    }
    public void TurnBlock(string findId)
    {
        block=switchBlocks.Find(b => b.id==findId);
        block.TurnBlock();
    }
} 
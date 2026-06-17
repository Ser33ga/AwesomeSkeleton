using UnityEngine;

public class PlaceablePart : MonoBehaviour
{
    public bool isStatic;
    public bool isPlaced;
    public Block currentBlock;
    public Block _currentBlock;
    
    public void PlaceBlock(Block block)
    {
        isPlaced=true;
        currentBlock=block;
    }
    public Block TakeBlock()
    {
        _currentBlock=currentBlock;
        currentBlock=null;
        isPlaced=false;
        return _currentBlock;
    }
}

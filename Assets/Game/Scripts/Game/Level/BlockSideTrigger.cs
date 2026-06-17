using UnityEngine;

public class BlockSideTrigger : MonoBehaviour
{
    public enum BlockSideTriggerType
    {
        In,
        Out,
        Both
    }
    public BlockSideTriggerType blockSideTriggerType;
    public Block block;
    public BlockSideTrigger neighbour;
    private Collider[] results = new Collider[5];
    public bool CanPassOut =>
        blockSideTriggerType == BlockSideTriggerType.Both ||
        blockSideTriggerType == BlockSideTriggerType.Out;
    public bool CanReceive =>
        blockSideTriggerType == BlockSideTriggerType.Both ||
        blockSideTriggerType == BlockSideTriggerType.In;
    public void CheckNeighbour()
    {
        neighbour = null;
        int count = Physics.OverlapBoxNonAlloc(transform.position, Vector3.one * 0.2f, results, Quaternion.identity, block.layerMask);
        for (int i = 0; i < count; i++)
        {
            if (results[i].TryGetComponent<BlockSideTrigger>(out var t) && t != this)
            {
                neighbour = t;
                break;
            }
        }
    }
}

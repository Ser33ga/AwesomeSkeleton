using System;
using System.Collections.Generic;
using UnityEngine;
public class BlocksEnergyManager:MonoBehaviour
{
    public List<Block> allBlocks = new List<Block>();

    public void Recalculate()
    {
        var reachable = new HashSet<Block>();
        var queue = new Queue<Block>();

        foreach (var block in allBlocks)
        {
            if (block.isSource)
            {
                reachable.Add(block);
                queue.Enqueue(block);
            }
        }

        // Flood fill по связям
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var trigger in current.blockSideTriggers)
            { 
                if (!trigger.CanPassOut) continue;
                if (trigger.neighbour == null || !trigger.neighbour.CanReceive) continue;

                var next = trigger.neighbour.block;
                if (reachable.Contains(next)) continue;

                reachable.Add(next);
                queue.Enqueue(next);
            }
        }

        foreach (var block in allBlocks)
            block.SetEnergy(reachable.Contains(block));
    }
    public void OnBlockMoved(Block block)
    {
        foreach (var trigger in block.blockSideTriggers)
            trigger.CheckNeighbour();
        Recalculate();
    }

    public void RegisterBlock(Block block)
    {
        allBlocks.Add(block);
        Recalculate();
    }

    public void UnregisterBlock(Block block)
    {
        allBlocks.Remove(block);
        Recalculate();
    }
    void Update()
    {
        //Recalculate();
    }
    public void Initialize()
    {
        allBlocks = new List<Block>(FindObjectsByType<Block>(FindObjectsSortMode.None));
        foreach (Block block in allBlocks)
        {
            block.Initialize();
            block.InitializeTriggers();
        }
        Recalculate();
    }
}
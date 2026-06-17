using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class Block : MonoBehaviour
{
    public List<BlockSideTrigger> blockSideTriggers=new List<BlockSideTrigger>();
    public float blockSize;
    public LayerMask layerMask;
    public bool hasEnergy;
    public bool isSource;
    public virtual void Initialize()
    {
        
    }
    public virtual void OnEnableBlock()
    {
        
    }
    public virtual void OnDisableBlock()
    {
        
    }
    public virtual void EnabledUpdate()
    {
        
    }
    public void InitializeTriggers()
    {
        foreach (BlockSideTrigger trigger in blockSideTriggers)
        {
            trigger.CheckNeighbour();
        }
    }
    public void SetEnergy(bool value)
    {
        if (hasEnergy == value)
        {
            return;
        } else
        {
            hasEnergy=value;
            if (hasEnergy)
            {
                OnEnableBlock();
            } else
            {
                OnDisableBlock();
            }
        }
    }
    void Update()
    {
        if (hasEnergy)
        {
            EnabledUpdate();
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using System;
public class ElementsTrap : Block
{
    public List<ElementZone> zones;
    public float zoneSize;
    public List<ElementZone> activeZones;
    public List<ElementZone> unactiveZones;
    public float currentDistanceToWall;
    public LayerMask raycastLayerMask;
    
    public Elements startElement;
    float raycastPointMagnitude;
    RaycastHit hit;
    private bool hasHit;
    public override void OnEnableBlock()
    {
        
        CheckDistanceToWall();
        GenerateElementZones();
    }
    public override void OnDisableBlock()
    {
        RemoveElementZones();
    }
    public override void EnabledUpdate()
    {
        CheckDistanceToWall();
        if (activeZones.Count != 0)
        {
            foreach(var zone in activeZones)
            {
                zone.Affect();
            }
        }
    }
    public void CheckDistanceToWall()
    {
        //Debug.DrawRay(transform.position + transform.forward * 2, transform.forward * (zones.Count * zoneSize), Color.red, 1f);
        if (Physics.Raycast(transform.position+transform.forward, transform.forward, out hit, zones.Count * zoneSize,raycastLayerMask))
        {
            hasHit=true;
            raycastPointMagnitude=Math.Abs((transform.position - hit.point).sqrMagnitude);
            if ( raycastPointMagnitude < zoneSize*zoneSize){
                currentDistanceToWall=0f;
                InitializeElementZones();
            }
            if (Math.Abs(raycastPointMagnitude - currentDistanceToWall*currentDistanceToWall) > 0.2f)
            {
                currentDistanceToWall=Vector3.Distance(transform.position,hit.point);
                InitializeElementZones();
            }
        } else
        {
            hasHit=false;
            if (Math.Abs(currentDistanceToWall - zones.Count * zoneSize) > 0.2f)
            {
                currentDistanceToWall=zones.Count*zoneSize;
                InitializeElementZones();
            }
        }
        
    }
    public void InitializeElementZones()
    {
        activeZones.Clear();
        unactiveZones.Clear();
        if (currentDistanceToWall<zoneSize) return;
        for (int i=0; i < zones.Count; i++)
        {
            if (i != zones.Count - 1)
            {
                zones[i].InitializeZone(startElement,zones[i+1]);
            } else
            {
                zones[i].InitializeZone(startElement,null);
            }
        }
        for (int i = 0; i < Mathf.Min(zones.Count, (int)(currentDistanceToWall / zoneSize)); i++)
        {
            unactiveZones.Add(zones[i]);
            if (i != 0)
            {
                unactiveZones[i].transform.position=transform.position+transform.forward*zoneSize*(i+1);
            } else
            {
                unactiveZones[i].transform.position=transform.position+transform.forward*zoneSize;
            }
        }
        
    }
    public void GenerateElementZones()
    {
        // Первый проход: активируем и переносим в activeZones
        for (int i = 0; i < unactiveZones.Count; i++)
        {
            unactiveZones[i].gameObject.SetActive(true);
            activeZones.Add(unactiveZones[i]);
        }
        // Второй проход: убираем все элементы из исходного списка
        unactiveZones.Clear();
    }

    public void RemoveElementZones()
    {
        // Первый проход: деактивируем и переносим в unactiveZones
        for (int i = 0; i < activeZones.Count; i++)
        {
            activeZones[i].gameObject.SetActive(false);
            unactiveZones.Add(activeZones[i]);
        }
        // Второй проход: очищаем activeZones
        activeZones.Clear();
    }
}
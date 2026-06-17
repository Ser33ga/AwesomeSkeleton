using UnityEngine;

public class ElementZone:MonoBehaviour
{
    public Elements currentElement;
    public Collider[] colliders=new Collider[32];
    private static readonly Elements[,] TransitionTable = new Elements[3, 3]
    {
        //         air,                 fire,           ice
        /* air */ { Elements.air, Elements.fire, Elements.ice },
        /* fire*/ { Elements.fire, Elements.fire, Elements.air },
        /* ice */ { Elements.ice,  Elements.air,  Elements.ice }
    };
    int counterList=0;
    public BoxCollider blowZone;
    public ElementZone nextZone;
    public void InitializeZone(Elements el, ElementZone zone)
    {
        blowZone=GetComponent<BoxCollider>();
        nextZone=zone;
        currentElement=el;
    }
    public static Elements GetResult(Elements currentZoneElement, Elements incomingElement)
    {
        return TransitionTable[(int)currentZoneElement, (int)incomingElement];
    }
    public static bool Propagate(ElementZone startZone, Elements incomingElement)
    {
        ElementZone current = startZone;
        Elements nextIncoming = incomingElement;
        bool changed = false;

        while (current != null)
        {
            Elements newElement = GetResult(current.currentElement, nextIncoming);
            if (newElement == current.currentElement)
                break; 

            current.ChangeZone(newElement);
            nextIncoming = newElement; 
            current = current.nextZone;
            changed = true;
        }
        return changed;
    }
    public void ChangeZone(Elements newElement)
    {
        if (currentElement == newElement) return;
        currentElement = newElement;
        
    }
    public void Affect()
    {
        counterList=Physics.OverlapBoxNonAlloc(transform.TransformPoint(blowZone.center), new Vector3(blowZone.size.x*0.5f,blowZone.size.y*0.5f,blowZone.size.z*0.5f),colliders,blowZone.transform.rotation);
        for(int i=0;i<counterList;i++)
        {
            if (colliders[i].TryGetComponent<IElementAffectable>(out var t))
            {
                t.GetAffect(currentElement);
            }
            if (colliders[i].TryGetComponent<ElementZone>(out var z))
            {
                Propagate(z, currentElement);
                
            }
        }
    }
}
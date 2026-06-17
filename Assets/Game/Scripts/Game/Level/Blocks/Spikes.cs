using UnityEngine;

public class Spikes : Block
{
    public BoxCollider spikeZone;
    public Collider[] colliders=new Collider[32];
    int counterList=0;
    public override void OnEnableBlock()
    {
        StartPush();
    }
    public override void OnDisableBlock()
    {
        Pull();
    }
    public void StartPush()
    {
        counterList=Physics.OverlapBoxNonAlloc(spikeZone.transform.position, new Vector3(spikeZone.size.x*0.5f,spikeZone.size.y*0.5f,spikeZone.size.z*0.5f),colliders,spikeZone.transform.rotation,layerMask);
        for(int i=0;i<counterList;i++)
        {
            if (colliders[i].TryGetComponent<Block>(out var t))
            {
                return;
            }
        }
        //Анимация начата потом Push() по триггеру
        Push();
    }
    public void Push()
    {
        
        counterList=Physics.OverlapBoxNonAlloc(spikeZone.transform.position, new Vector3(spikeZone.size.x*0.5f,spikeZone.size.y*0.5f,spikeZone.size.z*0.5f),colliders,spikeZone.transform.rotation);
        for(int i=0;i<counterList;i++)
        {
            if (colliders[i].TryGetComponent<ISpikeable>(out var t))
            {
                t.GetSpike();
            }
        }
    }
    public void Pull()
    {
        //Анимация в обратном порядке
    }
    public void OnDrawGizmos()
    {
        if (spikeZone == null) return;
    Gizmos.color = Color.red;
    Gizmos.matrix = Matrix4x4.TRS(spikeZone.transform.position, spikeZone.transform.rotation, Vector3.one);
    Gizmos.DrawWireCube(spikeZone.center, spikeZone.size);
    }
}
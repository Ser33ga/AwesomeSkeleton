using UnityEngine;

public class Piston : Block
{
    public BoxCollider pushZone;
    public Collider[] colliders=new Collider[32];
    int counterList=0;
    public override void OnEnableBlock()
    {
        Push();
    }
    public override void OnDisableBlock()
    {
        Pull();
    }
    public void StartPush()
    {
        counterList=Physics.OverlapBoxNonAlloc(pushZone.center, new Vector3(pushZone.size.x*0.5f,pushZone.size.y*0.5f,pushZone.size.z*0.5f),colliders,pushZone.transform.rotation, layerMask);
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
        counterList=Physics.OverlapBoxNonAlloc(pushZone.center, new Vector3(pushZone.size.x*0.5f,pushZone.size.y*0.5f,pushZone.size.z*0.5f),colliders,pushZone.transform.rotation);
        for(int i=0;i<counterList;i++)
        {
            if (colliders[i].TryGetComponent<IPushable>(out var t))
            {
                t.GetPush();
            }
        }
    }
    public void Pull()
    {
        //Анимация в обратном порядке
    }
}
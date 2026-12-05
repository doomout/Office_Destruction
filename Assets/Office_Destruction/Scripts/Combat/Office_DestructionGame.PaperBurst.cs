using System.Collections;
using UnityEngine;
namespace Office_Destruction
{
    public sealed partial class Office_DestructionGame
    {
        private IEnumerator ReleasePaperBurst(OfficeDefender unit,Vector3 direction,float range)
        {
            unit.paperBurstActive=true;
            // Lock the warned direction for the entire volley, allowing a sideways dodge.
            direction=direction.sqrMagnitude>.001f?direction.normalized:unit.transform.forward;
            Vector3 origin=unit.AimPoint+direction*.5f;
            try
            {
                for(int sheet=0;sheet<5;sheet++)
                {
                    float wait=sheet==0?0:.3f;
                    while(true)
                    {
                        if(unit==null||!unit.gameObject.activeInHierarchy||!unit.Alive||unit.Dormant||unit.PaperBurstInterrupted||!IsCurrentRoom(unit.room)||ended||menuPage!=MenuPage.Game||CombatLocked||unit.FrozenLeft>0||unit.StunLeft>0)yield break;
                        if(RunActive&&wait<=0)break;
                        yield return null;
                        if(RunActive)wait-=Time.deltaTime;
                    }
                    SpawnProjectile(origin,direction,unit.transform,false,false,14,range,unit.boss?18:10,unit.RangeScale);
                    unit.visual.GetComponent<OfficeCharacterVisual>()?.PlayAction("holding-right-shoot");
                    audioBus.EnemyAttack("paper",origin,.18f);
                }
            }
            finally{if(unit!=null)unit.paperBurstActive=false;}
        }
        // Shared phone geometry: a receiver, display and keypad readable while airborne.
        private Transform BuildOfficePhone(Transform parent,string name)
        {
            var root=new GameObject(name).transform;root.SetParent(parent,false);
            Shape(root,"Phone base",new Vector3(.12f,0,0),new Vector3(.95f,1.35f,.35f),Orange,false);
            Shape(root,"Phone display",new Vector3(.15f,.36f,.20f),new Vector3(.62f,.24f,.06f),Cyan,false);
            for(int row=0;row<4;row++)for(int col=0;col<3;col++)
                Shape(root,"Phone key",new Vector3(-.08f+col*.22f,.08f-row*.18f,.21f),new Vector3(.14f,.11f,.06f),Color.white,false);
            Shape(root,"Receiver handle",new Vector3(-.52f,.04f,.12f),new Vector3(.21f,1.18f,.25f),Navy,false);
            Shape(root,"Receiver speaker",new Vector3(-.48f,.72f,.18f),new Vector3(.48f,.34f,.40f),Navy,false);
            Shape(root,"Receiver microphone",new Vector3(-.48f,-.72f,.18f),new Vector3(.48f,.34f,.40f),Navy,false);
            return root;
        }
        public void BuildManagerPhone(OfficeDefender unit)
        {
            var phone=BuildOfficePhone(unit.visual,"Manager phone");phone.localScale=Vector3.one*.38f;
            new GameObject("Grip").transform.SetParent(phone,false);
        }
        private void ReleaseManagerPhone(OfficeDefender unit,Vector3 direction)
        {
            direction=direction.sqrMagnitude>.001f?direction.normalized:unit.transform.forward;
            var phone=BuildOfficePhone(world,"Flying giant phone");
            phone.position=unit.AimPoint+direction*.8f;phone.rotation=Quaternion.LookRotation(direction);
            var shot=phone.gameObject.AddComponent<OfficeProjectile>();shot.game=this;shot.owner=unit.transform;
            shot.direction=direction;shot.speed=10;shot.range=12;shot.damage=14;shot.radius=.65f;
            unit.visual.GetComponent<OfficeCharacterVisual>()?.PlayAction("holding-right-shoot");
            audioBus.EnemyAttack("paper",phone.position,.3f);
        }
        private void ReleaseDepartmentPaperFan(OfficeDefender unit,Vector3 direction)
        {
            Vector3 origin=unit.AimPoint+direction*.65f;
            for(int i=0;i<7;i++)
            {
                Vector3 ray=Quaternion.Euler(0,Mathf.Lerp(-35,35,i/6f),0)*direction;
                SpawnProjectile(origin,ray,unit.transform,false,false,12,16,10,1.3f);
            }
            unit.visual.GetComponent<OfficeCharacterVisual>()?.PlayAction("holding-right-shoot");
            audioBus.EnemyAttack("paper",origin,.3f);
        }
    }
}

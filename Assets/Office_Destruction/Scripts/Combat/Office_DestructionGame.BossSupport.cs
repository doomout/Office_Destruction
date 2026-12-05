using UnityEngine;
namespace Office_Destruction
{
    public sealed partial class Office_DestructionGame
    {
        private float bossSurvivalTime,bossDoubleDamageLeft,bossSupplyClock;
        private Transform bossSupply;
        private float DamageBoostLeft=>endlessMode?endlessDoubleDamageLeft:bossDoubleDamageLeft;
        private void ResetBossSupport()
        {
            bossSurvivalTime=bossDoubleDamageLeft=0;bossSupplyClock=12;
            if(bossSupply!=null){bossSupply.gameObject.SetActive(false);Destroy(bossSupply.gameObject);}bossSupply=null;
            ClearDoubleDamageVisual();
        }
        private void TickBossSupport(float dt)
        {
            if(endlessMode||!RunActive||CombatLocked||bossUnit==null||!bossUnit.Alive||!bossUnit.PhaseTwo)return;
            bossSurvivalTime+=dt;bossDoubleDamageLeft=Mathf.Max(0,bossDoubleDamageLeft-dt);TickDoubleDamageVisual(dt);
            // The existing health-based reward remains; survival is an alternative route.
            if(bossSurvivalTime>=60&&!orbitalRequested){RequestOrbitalWeapon();return;}
            bossSupplyClock-=dt;
            if(bossSupply==null&&bossSupplyClock<=0)
            {
                bossSupply=new GameObject("Boss damage boost supply").transform;bossSupply.SetParent(world,false);
                Vector3 away=player.position-bossUnit.transform.position;away.y=0;if(away.sqrMagnitude<.01f)away=Vector3.back;away.Normalize();
                Vector3 at=player.position+away*5;at.x=Mathf.Clamp(at.x,-current.width/2+2,current.width/2-2);at.z=Mathf.Clamp(at.z,current.start+2,current.end-2);at.y=.9f;bossSupply.position=at;
                var body=Shape(bossSupply,"Double damage crystal",Vector3.zero,Vector3.one*.7f,DoubleDamagePurple,false);body.GetComponent<Renderer>().sharedMaterial=EndlessGlow(DoubleDamagePurple);
                var label=new GameObject("Boost x2 label");label.transform.SetParent(bossSupply,false);label.transform.localPosition=Vector3.up*.85f;
                var text=label.AddComponent<TextMesh>();text.text="×2";text.font=OfficeGameFont.Shared;text.fontSize=48;text.characterSize=.08f;text.anchor=TextAnchor.MiddleCenter;text.color=Color.white;
                label.GetComponent<MeshRenderer>().sharedMaterial=text.font.material;
                audioBus.Play("thunder",.25f);bossSupplyClock=25;
            }
            if(bossSupply!=null)
            {
                bossSupply.GetChild(0).Rotate(0,80*dt,25*dt);
                bossSupply.GetChild(1).rotation=view.transform.rotation;
                if(Vector3.Distance(player.position+Vector3.up*.8f,bossSupply.position)<1.8f)
                {
                    bossDoubleDamageLeft=20;ShowDoubleDamagePickup();bossSupply.gameObject.SetActive(false);Destroy(bossSupply.gameObject);bossSupply=null;bossSupplyClock=25;
                }
            }
        }
        private void DrawBossSupport()
        {
            if(endlessMode||bossUnit==null||!bossUnit.PhaseTwo||!bossUnit.Alive||ended||CombatLocked)return;
            DrawDoubleDamageBadge();
            if(!orbitalRequested)HudTile(1194,112,HudSymbol.Clock,Mathf.CeilToInt(Mathf.Max(0,60-bossSurvivalTime)).ToString(),bossSurvivalTime/60,Cyan);
        }
    }
}

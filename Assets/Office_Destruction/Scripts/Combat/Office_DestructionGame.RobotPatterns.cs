using System.Collections;
using UnityEngine;
namespace Office_Destruction
{
    public sealed partial class Office_DestructionGame
    {
        private int robotPatternGeneration;
        private readonly System.Collections.Generic.List<GameObject> robotPatternRoots=new System.Collections.Generic.List<GameObject>();
        private void CancelRobotPatterns()
        {
            robotPatternGeneration++;
            foreach(var root in robotPatternRoots)if(root!=null){root.SetActive(false);Destroy(root);}
            robotPatternRoots.Clear();
        }
        public void RobotShockwave(OfficeDefender unit){StartCoroutine(RobotShockwaveRoutine(unit,robotPatternGeneration));}
        public void RobotMissiles(OfficeDefender unit){StartCoroutine(RobotMissileRoutine(unit,robotPatternGeneration));}
        private bool RobotPatternValid(OfficeDefender unit,int generation)=>generation==robotPatternGeneration&&unit!=null&&unit.Alive&&!CombatLocked&&!ended&&unit.StunLeft<=0&&unit.FrozenLeft<=0;
        private IEnumerator RobotShockwaveRoutine(OfficeDefender unit,int generation)
        {
            Vector3 center=unit.transform.position;center.y=.12f;
            var root=new GameObject("Robot ground shockwave").transform;root.SetParent(world,false);root.position=center;
            robotPatternRoots.Add(root.gameObject);
            DrawExecutiveRing(root,1,Orange);float radius=.5f;bool hit=false;
            audioBus.EnemyAttack("explosion",center,.5f);shake=Mathf.Max(shake,.8f);
            try
            {
                while(radius<19&&RobotPatternValid(unit,generation))
                {
                    if(RunActive)
                    {
                        float before=radius;radius=Mathf.Min(19,radius+Time.deltaTime*12);root.localScale=new Vector3(radius,1,radius);
                        Vector3 delta=player.position-center;float distance=new Vector2(delta.x,delta.z).magnitude;
                        if(!hit&&distance>=before-.7f&&distance<=radius+.7f&&delta.y<.8f&&ClearDefenseSight(center+Vector3.up,player.position+Vector3.up,unit.transform,null)){hit=true;DefenderContact(28);}
                    }
                    yield return null;
                }
            }
            finally{if(root!=null){robotPatternRoots.Remove(root.gameObject);Destroy(root.gameObject);}}
        }
        private IEnumerator RobotMissileRoutine(OfficeDefender unit,int generation)
        {
            // All three targets are fixed before the warning starts; never track a dodging player.
            Vector3 center=player.position;center.y=.08f;
            var root=new GameObject("Robot missile warnings").transform;root.SetParent(world,false);
            robotPatternRoots.Add(root.gameObject);
            var points=new Vector3[3];var missiles=new Transform[3];
            for(int i=0;i<3;i++)
            {
                points[i]=center+Quaternion.Euler(0,i*120,0)*Vector3.forward*(i==0?0:4.5f);
                points[i].x=Mathf.Clamp(points[i].x,-current.width/2+1,current.width/2-1);points[i].z=Mathf.Clamp(points[i].z,current.start+1,current.end-1);
                var warning=new GameObject("Missile impact circle").transform;warning.SetParent(root,false);warning.position=points[i];DrawExecutiveRing(warning,3.1f,Orange);
                missiles[i]=Shape(root,"Descending rocket",points[i]+Vector3.up*24,new Vector3(.35f,1.8f,.35f),Orange,false,PrimitiveType.Capsule).transform;
            }
            float elapsed=0;
            try
            {
                while(elapsed<1.5f&&RobotPatternValid(unit,generation))
                {
                    if(RunActive){elapsed+=Time.deltaTime;for(int i=0;i<3;i++)missiles[i].position=points[i]+Vector3.up*Mathf.Lerp(24,0,Mathf.Clamp01((elapsed-.7f)/.8f));}
                    yield return null;
                }
                if(!RobotPatternValid(unit,generation))yield break;
                foreach(var point in points)
                {
                    Impact(point+Vector3.up*.4f,Orange,Vector3.up,20);audioBus.EnemyAttack("explosion",point,.4f);
                    if(Vector3.Distance(player.position,point)<3.1f&&ClearDefenseSight(point+Vector3.up,player.position+Vector3.up,unit.transform,null))DefenderContact(32);
                }
                shake=Mathf.Max(shake,1);
            }
            finally{if(root!=null){robotPatternRoots.Remove(root.gameObject);Destroy(root.gameObject);}}
        }
    }
}

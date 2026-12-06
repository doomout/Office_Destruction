using UnityEngine;
namespace Office_Destruction
{
    public sealed partial class Office_DestructionGame
    {
        private int saberSlashIndex=-1,saberBlocks;
        private float saberBlockFxTime;
        private bool SaberEquipped => weaponIndex==0 && (!endlessMode||endlessSaber) && !EndlessMechActive;
        private bool SaberGuardHeld => SaberEquipped && UnityEngine.InputSystem.Keyboard.current!=null &&
            (UnityEngine.InputSystem.Keyboard.current.leftShiftKey.isPressed || UnityEngine.InputSystem.Keyboard.current.rightShiftKey.isPressed);
        public bool SaberGuarding => SaberGuardHeld && RunActive && !CombatLocked && whirlwindLeft<=0 && swing<=.001f;
        public bool IsGuardingSaber(Transform root)=>root==avatar && SaberGuarding;
        private void ResetSaberState(){saberSlashIndex=-1;saberBlocks=0;saberBlockFxTime=-1;}
        public bool TryBlockSaber(Vector3 contact)
        {
            if(!SaberGuarding)return false;
            saberBlocks=Mathf.Min(999,saberBlocks+1);
            if(Time.time<saberBlockFxTime)return true;
            saberBlockFxTime=Time.time+.08f;
            Vector3 center=player.position+Vector3.up*1.35f+avatar.forward*.8f;
            Vector3 away=contact-center;if(away.sqrMagnitude<.1f)away=avatar.forward;
            for(int i=0;i<10;i++)Fx("Saber deflection spark",center,Vector3.one*.07f,i%2==0?Cyan:Color.white,.25f,away.normalized*4+Random.onUnitSphere*2);
            Trail(center-avatar.right*.45f,center+avatar.right*.45f,Cyan);
            audioBus.EnemyAttack("swing",center,.24f);shake=Mathf.Max(shake,.2f);
            return true;
        }
        private Quaternion SaberSwingRotation(float remaining)
        {
            if(remaining<=0)return Quaternion.identity;
            Vector3 from,to;
            switch((saberSlashIndex+4)%4)
            {
                case 0:from=new Vector3(0,75,-15);to=new Vector3(0,-75,15);break;
                case 1:from=new Vector3(0,-75,15);to=new Vector3(0,75,-15);break;
                case 2:from=new Vector3(-50,55,-35);to=new Vector3(55,-55,35);break;
                default:from=new Vector3(65,-35,25);to=new Vector3(-65,35,-25);break;
            }
            float t=1-Mathf.Clamp01(remaining);
            return t<.65f?Quaternion.Slerp(Quaternion.Euler(from),Quaternion.Euler(to),Mathf.SmoothStep(0,1,t/.65f)):
                Quaternion.Slerp(Quaternion.Euler(to),Quaternion.identity,Mathf.SmoothStep(0,1,(t-.65f)/.35f));
        }
        // The attack sweeps across the body on Y, then returns to the forward rest pose.
        private static Quaternion HorizontalSwingRotation(float remaining)
        {
            if(remaining<=0)return Quaternion.identity;
            float t=1-Mathf.Clamp01(remaining);
            float angle=t<.65f?Mathf.Lerp(75,-75,Mathf.SmoothStep(0,1,t/.65f)):Mathf.Lerp(-75,0,Mathf.SmoothStep(0,1,(t-.65f)/.35f));
            return Quaternion.Euler(0,angle,0);
        }
        private void UpdateWeaponSwingPose()
        {
            var trail=weapon.GetComponentInChildren<TrailRenderer>();
            if(trail!=null)trail.emitting=SaberEquipped&&swing>0&&!SaberGuarding;
            if(SaberGuarding){weapon.localPosition=new Vector3(.25f,1.35f,.45f);weapon.localRotation=Quaternion.Euler(-65,-15,-20);return;}
            weapon.localPosition=thunderLeft>0?new Vector3(.48f,1.65f,.1f):new Vector3(.48f,weaponIndex==0?1.15f:.95f,.25f);
            weapon.localRotation=thunderLeft>0?Quaternion.Euler(-90,0,0):weaponIndex==0?SaberSwingRotation(swing):Quaternion.Euler(weaponIndex==4?swing*100-20:-swing*60,-swing*25,0);
        }
    }
}

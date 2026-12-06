using UnityEngine;
namespace Office_Destruction
{
    [UnityEngine.Scripting.APIUpdating.MovedFrom(true, "OfficeRampage", null, "OfficeCharacterVisual")]
    public sealed partial class OfficeCharacterVisual : MonoBehaviour
    {
        private Office_DestructionGame game;
        private GameObject model;
        private Animation animationPlayer;
        private Vector3 previous;
        private float actionLeft;
        private bool cinematicAction;
        private string playing,upperAction;
        private bool playerLayers,upperGuard;
        private void ConfigurePlayerLayers()
        {
            playerLayers=false;upperAction=null;upperGuard=false;
            if(!game.IsPlayerVisual(transform)||animationPlayer==null)return;
            Transform abdomen=null;
            foreach(var bone in model.GetComponentsInChildren<Transform>())if(bone.name=="Abdomen"){abdomen=bone;break;}
            if(abdomen==null)return;
            foreach(string clip in new[]{"attack-melee-right","holding-right-shoot"})
            {
                var state=animationPlayer[clip];if(state==null)continue;
                state.layer=1;state.AddMixingTransform(abdomen,true);
            }
            playerLayers=true;
        }
        private void UpperAction(string clip,float duration)
        {
            var state=animationPlayer[clip];if(state==null)return;
            upperGuard=false;upperAction=clip;actionLeft=duration;state.wrapMode=WrapMode.Once;state.time=0;state.speed=1;
            animationPlayer.CrossFade(clip,.08f,PlayMode.StopSameLayer);
        }
        private void StopUpperAction()
        {
            if(upperAction!=null)animationPlayer.Blend(upperAction,0,.1f);
            upperAction=null;upperGuard=false;actionLeft=0;
        }
        private static OfficeCharacterCatalog catalog;
        public static void Attach(Transform root,Office_DestructionGame owner,bool boss)
        {
            if(catalog==null) catalog=Resources.Load<OfficeCharacterCatalog>("OfficeCharacters/Catalog");
            if(catalog==null) return;
            var visual=root.gameObject.AddComponent<OfficeCharacterVisual>(); visual.game=owner;
            visual.SetIdentity(false,boss?1:0,boss?10:0); visual.previous=root.position;
        }
        public void SetIdentity(bool female,int index,int rank)
        {
            var choices=female?catalog.female:catalog.male;
            if(choices==null || choices.Length==0) return;
            if(model!=null) { model.SetActive(false); Destroy(model); }
            model=Instantiate(choices[(index+rank)%choices.Length],transform,false); model.name="Character model";
            animationPlayer=model.GetComponentInChildren<Animation>(); playing=null; actionLeft=0;
            CacheHandBones(); ConfigurePlayerLayers(); previous=transform.position; Play("idle"); HidePrimitives();
        }
        public void RefreshLegacy() { HidePrimitives(); }
        private void HidePrimitives()
        {
            foreach(Transform child in transform)
            {
                if(child==model?.transform || IsHeldItem(child.name) || child.name=="Security cap" || child.name=="Security badge") continue;
                var renderer=child.GetComponent<Renderer>(); if(renderer!=null) renderer.enabled=false;
            }
        }
        public void PlaySaberSlash()
        {
            if(playerLayers){UpperAction("attack-melee-right",.25f);return;}
            actionLeft=.25f;cinematicAction=false;playing=null;Play("attack-melee-right",true);
            if(animationPlayer!=null&&animationPlayer["attack-melee-right"]!=null)animationPlayer["attack-melee-right"].time=0;
        }
        public void PlayAction(string clip,bool duringCinematic=false)
        {
            if(actionLeft>.15f || animationPlayer==null || animationPlayer[clip]==null) return;
            if(playerLayers){cinematicAction=duringCinematic;UpperAction(clip,.55f);return;}
            actionLeft=.55f; cinematicAction=duringCinematic; Play(clip,true);
        }
        private void Play(string clip,bool once=false)
        {
            if(animationPlayer==null || animationPlayer[clip]==null || playing==clip) return;
            var state=animationPlayer[clip]; state.wrapMode=once?WrapMode.Once:WrapMode.Loop;
            animationPlayer.CrossFade(clip,.12f); playing=clip;
        }
        private void LateUpdate()
        {
            UpdateAnimation();
            FollowHeldItems();
        }
        private void UpdateAnimation()
        {
            HidePrimitives();
            if(game==null || animationPlayer==null) return;
            var unit=GetComponentInParent<OfficeDefender>();
            bool frozen=unit!=null && (unit.FrozenLeft>0 || unit.StunLeft>0);
            bool clockOut=game.IsClockOutWalker(transform);
            bool stopped=!game.RunActive || frozen || (game.CombatLocked && !cinematicAction && !clockOut);
            foreach(AnimationState state in animationPlayer) state.speed=stopped?0:1;
            Vector3 delta=transform.position-previous; delta.y=0; previous=transform.position;
            if(stopped) return;
            float speed=delta.magnitude/Mathf.Max(.001f,Time.deltaTime);
            if(playerLayers)
            {
                // Locomotion keeps its own layer, even while strafing and firing or guarding.
                Play(speed>6?"sprint":speed>.15f?"walk":"idle");
                if(clockOut){StopUpperAction();return;}
                if(game.IsGuardingSaber(transform)||game.IsRaisingHammer(transform))
                {
                    if(!upperGuard){UpperAction("attack-melee-right",0);upperGuard=true;}
                    var upper=animationPlayer["attack-melee-right"];
                    if(upper!=null){upper.enabled=true;upper.weight=1;upper.normalizedTime=.35f;upper.speed=0;animationPlayer.Sample();}
                    return;
                }
                if(upperGuard)StopUpperAction();
                if(actionLeft>0){actionLeft=Mathf.Max(0,actionLeft-Time.deltaTime);if(actionLeft<=0){StopUpperAction();cinematicAction=false;}}
                return;
            }
            if(clockOut){actionLeft=0;cinematicAction=false;Play(speed>.15f?"walk":"idle");return;}
            if(game.IsGuardingSaber(transform)||game.IsRaisingHammer(transform))
            {
                Play("attack-melee-right",true);
                var pose=animationPlayer["attack-melee-right"];
                if(pose!=null) { pose.normalizedTime=.35f; pose.speed=0; animationPlayer.Sample(); }
                return;
            }
            if(actionLeft>0) { actionLeft=Mathf.Max(0,actionLeft-Time.deltaTime); if(actionLeft>0) return; cinematicAction=false; }
            Play(speed>6?"sprint":speed>.15f?"walk":"idle");
        }
    }
}

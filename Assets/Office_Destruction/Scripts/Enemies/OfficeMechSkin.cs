using System.Collections.Generic;
using UnityEngine;
namespace Office_Destruction
{
    // Quaternius George (CC0). The skin is visual only; existing colliders remain authoritative.
    public sealed class OfficeMechSkin : MonoBehaviour
    {
        private Office_DestructionGame game;
        private OfficeDefender unit;
        private Transform model;
        private Animation animationPlayer;
        private Material material;
        private Vector3 previous;
        private float actionLeft;
        private string playing;
        private readonly List<Mesh> wreckMeshes=new List<Mesh>();
        public Transform RightHand { get; private set; }
        public Transform LeftHand { get; private set; }
        public Transform RightWeapon,LeftWeapon;
        public static OfficeMechSkin Attach(Transform root,Office_DestructionGame owner,OfficeDefender boss=null)
        {
            var prefab=Resources.Load<GameObject>("OfficeMechs/George");
            if(prefab==null){Debug.LogError("로봇 모델을 찾지 못했습니다: Resources/OfficeMechs/George");return null;}
            var skin=root.gameObject.AddComponent<OfficeMechSkin>();skin.game=owner;skin.unit=boss;skin.previous=root.position;
            foreach(var r in root.GetComponentsInChildren<Renderer>())
                if(!r.name.Contains("energy")&&!r.name.Contains("Energy"))r.enabled=false;
            skin.model=Instantiate(prefab,root,false).transform;skin.model.name="George mech skin";
            foreach(var c in skin.model.GetComponentsInChildren<Collider>()){c.enabled=false;Destroy(c);}
            skin.animationPlayer=skin.model.GetComponentInChildren<Animation>();
            if(skin.animationPlayer==null)skin.animationPlayer=skin.model.gameObject.AddComponent<Animation>();
            foreach(var clip in Resources.LoadAll<AnimationClip>("OfficeMechs/George"))
                if(clip.legacy&&!clip.name.StartsWith("__preview__")&&skin.animationPlayer[clip.name]==null)skin.animationPlayer.AddClip(clip,clip.name);
            skin.Play("Idle");skin.animationPlayer.Sample();
            var renderers=skin.model.GetComponentsInChildren<Renderer>();
            if(renderers.Length>0)
            {
                Bounds bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
                float scale=6.4f/Mathf.Max(.01f,bounds.size.y);skin.model.localScale*=scale;
                Vector3 offset=root.InverseTransformVector(new Vector3(bounds.center.x-root.position.x,bounds.min.y-root.position.y,bounds.center.z-root.position.z));
                skin.model.localPosition-=offset*scale;
            }
            skin.material=new Material(Shader.Find("Universal Render Pipeline/Lit"));skin.material.color=Color.white;
            skin.material.mainTexture=Resources.Load<Texture2D>("OfficeMechs/George_Texture");
            skin.material.SetFloat("_Metallic",.55f);skin.material.SetFloat("_Smoothness",.45f);
            foreach(var r in renderers){var mats=r.sharedMaterials;for(int i=0;i<mats.Length;i++)mats[i]=skin.material;r.sharedMaterials=mats;}
            foreach(var t in skin.model.GetComponentsInChildren<Transform>())
            {if(t.name=="PalmP.R")skin.RightHand=t;if(t.name=="PalmP.L")skin.LeftHand=t;}
            return skin;
        }
        public void Action(string name,float duration)
        {actionLeft=duration;Play(name,true);}
        private void Play(string name,bool once=false)
        {
            if(animationPlayer==null)return;
            foreach(AnimationState state in animationPlayer)
                if(state.name==name||state.name.EndsWith("|"+name))
                {if(playing!=state.name||once){state.wrapMode=once?WrapMode.ClampForever:WrapMode.Loop;animationPlayer.CrossFade(state.name,.12f);playing=state.name;}return;}
        }
        private void LateUpdate()
        {
            if(game==null||model==null)return;
            float distance=Vector3.Distance(previous,transform.position);previous=transform.position;
            bool active=game.RunActive&&!game.CombatLocked&&(unit==null||(unit.Alive&&unit.FrozenLeft<=0&&unit.StunLeft<=0));
            foreach(AnimationState state in animationPlayer)state.speed=active?1:0;
            if(RightWeapon!=null&&RightHand!=null)RightWeapon.position=RightHand.position;
            if(LeftWeapon!=null&&LeftHand!=null)LeftWeapon.position=LeftHand.position;
            if(!active)return;
            actionLeft=Mathf.Max(0,actionLeft-Time.deltaTime);
            if(actionLeft<=0)Play(distance>.002f?"Walk":"Idle");
        }
        // Bake the current pose and cut triangles at the waist for the existing ejection finale.
        public void PrepareWreck()
        {
            if(model==null)return;
            foreach(var renderer in model.GetComponentsInChildren<Renderer>())
            {
                Mesh source=null;bool temporary=false;
                if(renderer is SkinnedMeshRenderer skinned){source=new Mesh();skinned.BakeMesh(source);temporary=true;}
                else {var filter=renderer.GetComponent<MeshFilter>();if(filter!=null)source=filter.sharedMesh;}
                if(source==null)continue;
                var vertices=source.vertices;var uv=source.uv;var triangles=source.triangles;
                var matrix=transform.worldToLocalMatrix*renderer.transform.localToWorldMatrix;
                for(int i=0;i<vertices.Length;i++)vertices[i]=matrix.MultiplyPoint3x4(vertices[i]);
                for(int half=0;half<2;half++)
                {
                    var positions=new List<Vector3>();var texcoords=new List<Vector2>();var indices=new List<int>();
                    for(int i=0;i<triangles.Length;i+=3)
                    {
                        var polygon=new List<CutVertex>();
                        for(int k=0;k<3;k++){int index=triangles[i+k];polygon.Add(new CutVertex{p=vertices[index],uv=uv.Length==vertices.Length?uv[index]:Vector2.zero});}
                        var clipped=new List<CutVertex>();
                        for(int k=0;k<polygon.Count;k++)
                        {
                            var a=polygon[k];var b=polygon[(k+1)%polygon.Count];bool insideA=half==1?a.p.y>=3.44f:a.p.y<=3.44f;bool insideB=half==1?b.p.y>=3.44f:b.p.y<=3.44f;
                            if(insideA)clipped.Add(a);
                            if(insideA!=insideB){float t=(3.44f-a.p.y)/(b.p.y-a.p.y);clipped.Add(new CutVertex{p=Vector3.Lerp(a.p,b.p,t),uv=Vector2.Lerp(a.uv,b.uv,t)});}
                        }
                        for(int k=1;k+1<clipped.Count;k++)foreach(int n in new[]{0,k,k+1}){indices.Add(positions.Count);positions.Add(clipped[n].p-(half==1?Vector3.up*4:Vector3.zero));texcoords.Add(clipped[n].uv);}
                    }
                    var part=new GameObject(half==1?"Mech upper shell":"Mech lower shell");part.transform.SetParent(transform,false);part.transform.localPosition=half==1?Vector3.up*4:Vector3.zero;
                    var mesh=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};mesh.SetVertices(positions);mesh.SetUVs(0,texcoords);mesh.SetTriangles(indices,0);mesh.RecalculateNormals();mesh.RecalculateBounds();wreckMeshes.Add(mesh);
                    part.AddComponent<MeshFilter>().sharedMesh=mesh;part.AddComponent<MeshRenderer>().sharedMaterial=material;
                }
                if(temporary)Destroy(source);
            }
            model.gameObject.SetActive(false);enabled=false;
        }
        private struct CutVertex {public Vector3 p;public Vector2 uv;}
        private void OnDestroy(){if(material!=null)Destroy(material);foreach(var mesh in wreckMeshes)if(mesh!=null)Destroy(mesh);}
    }
}

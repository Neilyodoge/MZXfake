using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace MZXFake.Combat
{
    public sealed class CombatAnimation : MonoBehaviour
    {
        public CombatArtSet art;
        public Animator animator;
        public float locomotion;
        public Vector3 localMovement;
        private PlayableGraph graph;
        private AnimationMixerPlayable mixer, directionMixer;
        private AnimationClipPlayable idle, run, action;
        private AnimationClipPlayable[] directions;
        private readonly float[] directionWeights = new float[8];
        public int DominantDirection { get; private set; }
        public bool HasDirectionalAnimation => directions != null && directions.Length == 8;
        public float DirectionWeight(int index) => directionWeights[index];
        private float actionUntil, actionEnd;
        private bool holdAction;
        private int actionEase;private float easedStart,easedDuration,easedAt;

        private void OnEnable()
        {
            if (art == null || art.idle == null || art.run == null || animator == null) return;
            animator.runtimeAnimatorController = null;animator.applyRootMotion = false;
            graph = PlayableGraph.Create("MZX original animation clips");graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
            mixer = AnimationMixerPlayable.Create(graph,3);idle = AnimationClipPlayable.Create(graph,art.idle);graph.Connect(idle,0,mixer,0);
            bool eight = art.runDirections != null && art.runDirections.Length == 8;
            if (eight) for(int i=0;i<8;i++) if(art.runDirections[i]==null)eight=false;
            if (eight)
            {
                directionMixer = AnimationMixerPlayable.Create(graph,8);directions = new AnimationClipPlayable[8];
                for(int i=0;i<8;i++){directions[i]=AnimationClipPlayable.Create(graph,art.runDirections[i]);graph.Connect(directions[i],0,directionMixer,i);}
                directionMixer.SetInputWeight(0,1f);graph.Connect(directionMixer,0,mixer,1);
            }
            else {run=AnimationClipPlayable.Create(graph,art.run);graph.Connect(run,0,mixer,1);}
            AnimationPlayableOutput.Create(graph,"Original model",animator).SetSourcePlayable(mixer);mixer.SetInputWeight(0,1f);graph.Play();
        }
        private void Update()
        {
            if(!graph.IsValid())return;Loop(idle,art.idle);
            if(HasDirectionalAnimation)
            {
                float angle=Mathf.Repeat(Mathf.Atan2(localMovement.x,localMovement.z)*Mathf.Rad2Deg,360f)/45f;
                int first=Mathf.FloorToInt(angle)%8,second=(first+1)%8;float blend=angle-Mathf.Floor(angle);
                DominantDirection=blend>.5f?second:first;
                for(int i=0;i<8;i++){Loop(directions[i],art.runDirections[i]);directionWeights[i]=i==first?1f-blend:i==second?blend:0f;directionMixer.SetInputWeight(i,directionWeights[i]);}
            }
            else Loop(run,art.run);
            if(actionEase>0 && action.IsValid()){float t=Mathf.Clamp01((Time.time-easedAt)/easedDuration);float value=actionEase==1?t*t:actionEase==2?1-(1-t)*(1-t):t<.5f?2*t*t:1-Mathf.Pow(-2*t+2,2)/2;action.SetTime(Mathf.Lerp(easedStart,actionEnd,value));}
            bool acting=action.IsValid()&&(holdAction||Time.time<actionUntil);float weight=acting?1f:0f;
            mixer.SetInputWeight(2,weight);mixer.SetInputWeight(0,(1f-weight)*(1f-locomotion));mixer.SetInputWeight(1,(1f-weight)*locomotion);
            if(holdAction&&action.IsValid()&&Time.time>=actionUntil)action.SetTime(Mathf.Max(0f,actionEnd-.001f));
        }
        private static void Loop(AnimationClipPlayable playable,AnimationClip clip)
        {if(clip.length>0f && playable.GetTime()>=clip.length)playable.SetTime(playable.GetTime()%clip.length);}
        private void PlayAction(AnimationClip clip,float speed=1f,bool hold=false,float start=0f,float end=-1f)
        {
            if(clip==null||!graph.IsValid())return;actionEase=0;if(action.IsValid()){mixer.DisconnectInput(2);graph.DestroyPlayable(action);}
            action=AnimationClipPlayable.Create(graph,clip);if(end<0f)end=clip.length;actionEnd=Mathf.Min(end,clip.length);
            action.SetTime(start);action.SetDuration(actionEnd);action.SetSpeed(speed);graph.Connect(action,0,mixer,2);
            holdAction=hold;actionUntil=Time.time+(actionEnd-start)/Mathf.Max(.01f,speed);
        }
        public void PlaySkill(AnimationClip clip,float speed=1f)=>PlayAction(clip,speed);
        public void PlaySkillTrim(AnimationClip clip,Vector2 trim,float speed=1f)=>PlayAction(clip,speed,false,trim.x,trim.y);
        public void PlaySkillTrimEased(AnimationClip clip,Vector2 trim,float duration,int ease)
        {PlayAction(clip,(trim.y-trim.x)/Mathf.Max(.01f,duration),false,trim.x,trim.y);if(ease<=0 || !action.IsValid())return;actionEase=ease;easedStart=trim.x;easedDuration=Mathf.Max(.01f,duration);easedAt=Time.time;action.SetSpeed(0);}
        public void PlayAttack(float speed=1f)=>PlayAction(art.attack,speed*(art.attackTrim.y-art.attackTrim.x)/Mathf.Max(.01f,art.attackAnimationDuration),false,art.attackTrim.x,art.attackTrim.y);
        public void PlayDodge()=>PlayAction(art.dodge,(art.dodgeTrim.y-art.dodgeTrim.x)/(5f/17.5f),false,art.dodgeTrim.x,art.dodgeTrim.y);
        public void PlayCannonPrepare()=>PlayAction(art.cannonPrepare,(art.cannonPrepareTrim.y-art.cannonPrepareTrim.x)/2f,false,art.cannonPrepareTrim.x,art.cannonPrepareTrim.y);
        public void PlayCannonFire()=>PlayAction(art.cannonFire,(art.cannonFireTrim.y-art.cannonFireTrim.x)/.35f,false,art.cannonFireTrim.x,art.cannonFireTrim.y);
        public void PlayHit()=>PlayAction(art.hit);
        public void PlayDeath()=>PlayAction(art.death,art.deathSpeed,true);
        public void SetSuspended(bool suspended){if(graph.IsValid())mixer.SetSpeed(suspended?0:1);}
        public void ResetAnimation(){holdAction=false;actionUntil=0f;locomotion=0f;localMovement=Vector3.zero;}
        private void OnDisable(){if(graph.IsValid())graph.Destroy();directions=null;}
    }
}

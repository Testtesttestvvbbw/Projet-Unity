using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[InitializeOnLoad]
internal static class MuseeAccueilTest
{
    private static Transform m, wrist;
    private static XRSimpleInteractable screen, door, button;
    private static NearFarInteractor hand;
    private static XRGrabInteractable[] items;
    private static Vector3[] bases;
    private static GameObject sub, panel;
    private static AudioSource voice;
    private static VideoPlayer video;
    private static double started, stamp, frame;
    private static int step;
    private static bool greeting;
    private static float lo=10, hi=-10;
    static MuseeAccueilTest(){var k=SessionState.GetString("MuseeAccueil.Test","");if(k=="Ready")EditorApplication.delayCall+=()=>{SessionState.SetString("MuseeAccueil.Test","Enter");EditorApplication.isPlaying=true;};else if(k=="Enter"){if(EditorApplication.isPlaying)Begin();else EditorApplication.playModeStateChanged+=OnPlay;}}
    private static void OnPlay(PlayModeStateChange s){if(s!=PlayModeStateChange.EnteredPlayMode)return;EditorApplication.playModeStateChanged-=OnPlay;Begin();}
    private static void Begin(){started=EditorApplication.timeSinceStartup;EditorApplication.update+=Tick;}
    private static void Assert(bool x,string msg){if(!x)throw new InvalidOperationException(msg);}
    private static void Select(XRBaseInteractable a,bool enter){var manager=hand.interactionManager;if(enter)manager.SelectEnter((IXRSelectInteractor)hand,(IXRSelectInteractable)a);else manager.SelectExit((IXRSelectInteractor)hand,(IXRSelectInteractable)a);}
    private static void Tap(XRBaseInteractable a){Select(a,true);Select(a,false);}
    private static void Tick(){if(!EditorApplication.isPlaying)return;double now=EditorApplication.timeSinceStartup;try{
       if(now-started>24)throw new Exception("Délai étape "+step+" vidéo="+(video!=null?video.time:0));
       if(step==0&&now-started>1){var roots=SceneManager.GetActiveScene().GetRootGameObjects();m=roots.Single(g=>g.name=="ToutLeMusee").transform;hand=roots.Single(g=>g.name=="XR Origin (XR Rig)").GetComponentsInChildren<NearFarInteractor>().First(h=>h.isActiveAndEnabled);screen=m.Find("Cinema/Ecran blanc").GetComponent<XRSimpleInteractable>();video=screen.GetComponent<VideoPlayer>();door=m.Find("Portes battantes/Porte - Entrée latérale/Battant/Poignée XR").GetComponent<XRSimpleInteractable>();button=m.Find("Bureau/Bouton VR — Histoire de l’informatique").GetComponent<XRSimpleInteractable>();panel=m.Find("Bureau/Panneau — Histoire de l’informatique").gameObject;var n=m.Find("Personnage");sub=n.Find("Sous-titre accueil").gameObject;voice=n.GetComponentsInChildren<AudioSource>().Single(x=>x.clip!=null&&x.clip.name=="BonjourMusee");wrist=n.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.LeftHand);items=m.Find("Bureau/Expositions rétro").GetComponentsInChildren<XRGrabInteractable>();Assert(items.Length==2,"Deux objets attendus");bases=items.Select(x=>x.transform.position).ToArray();Tap(screen);Tap(door);Tap(button);Assert(panel.activeSelf,"Le panneau ne s’ouvre pas");Select(items[0],true);Assert(items[0].isSelected,"Disquette non saisie");step=1;stamp=now;}
       if(step>0){if(sub.activeSelf&&voice.isPlaying)greeting=true;if(!sub.activeSelf){lo=Mathf.Min(lo,wrist.position.y);hi=Mathf.Max(hi,wrist.position.y);}}
       if(step==1&&now-stamp>.55){Select(items[0],false);Tap(button);Assert(!panel.activeSelf,"Le panneau ne se ferme pas");Select(items[1],true);Assert(items[1].isSelected,"Souris non saisie");step=2;stamp=now;}
       if(step==2&&now-stamp>.55){Select(items[1],false);step=3;}
       if(step==3&&video.isPlaying&&video.time>.45){Tap(screen);frame=video.time;Assert(!video.isPlaying,"Pause ignorée");step=4;stamp=now;}
       if(step==4&&now-stamp>1.25){Assert(!video.isPlaying,"Pause non maintenue");frame=video.time;step=6;stamp=now;}
       if(step==6&&now-stamp>.75){Assert(!video.isPlaying&&Math.Abs(video.time-frame)<.05,"La vidéo avance en pause: "+frame+" -> "+video.time+" (frame="+video.frame+")");Tap(screen);step=5;stamp=now;}
       if(step==5&&now-stamp>4.4){Assert(video.isPlaying&&video.time>frame+.25,"Reprise non confirmée");Assert(greeting&&!sub.activeSelf,"Voix/sous-titre absents ou toujours actifs");for(int i=0;i<2;i++)Assert(Vector3.Distance(items[i].transform.position,bases[i])<.002f,"Retour objet "+i);Assert(hi-lo>.004f&&lo<.74f,"Frappe hors clavier ou immobile: "+lo+".."+hi);Finish($"PASS — vidéo lecture/pause/reprise à {frame:F2}s, panneau ouvert/fermé, deux prises et retours, voix et sous-titre, poignet Y={lo:F3}–{hi:F3}m.");}
    }catch(Exception e){Finish("FAIL étape "+step+": "+e.Message);}}
    private static void Finish(string s){EditorApplication.update-=Tick;SessionState.SetString("MuseeAccueil.Result",s);SessionState.SetString("MuseeAccueil.Test","Done");Debug.Log(s);EditorApplication.isPlaying=false;}
}

using UnityEngine;
public class Probe : MonoBehaviour {
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Boot(){
  var go=new GameObject("Android Probe");
  var camera=go.AddComponent<Camera>();
  camera.clearFlags=CameraClearFlags.SolidColor;
  camera.backgroundColor=new Color(.04f,.08f,.12f);
  go.AddComponent<Probe>();
 }
 void OnGUI(){
  var s=new GUIStyle(GUI.skin.label);
  s.alignment=TextAnchor.MiddleCenter;
  s.fontSize=Mathf.Max(18,Screen.width/32);
  s.normal.textColor=new Color(.7f,1,.1f);
  GUI.Label(new Rect(0,0,Screen.width,Screen.height),"ANDROID EXPORT TEST\nUnity "+Application.unityVersion+"  /  "+Application.platform+"\n"+((int)Time.time)+" s",s);
 }
}

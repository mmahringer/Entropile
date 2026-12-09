// Minimal Unity API stubs (signatures as in Unity 6) for compile-checking outside the editor.
using System;
namespace UnityEngine {
 public class Object{ public string name{get;set;} public static T FindAnyObjectByType<T>() where T:Object=>null; public static void DontDestroyOnLoad(Object o){} public static void Destroy(Object o){} }
 public class Component:Object{ public GameObject gameObject=>null; }
 public class Behaviour:Component{} public class MonoBehaviour:Behaviour{}
 public sealed class GameObject:Object{ public GameObject(string n){} public T AddComponent<T>() where T:Component=>null; }
 public sealed class AudioListener:Behaviour{}
 public sealed class AudioClip:Object{ public static AudioClip Create(string n,int len,int ch,int freq,bool stream)=>null; public bool SetData(float[] d,int off)=>true; }
 public sealed class AudioSource:Behaviour{ public AudioClip clip{get;set;} public bool loop{get;set;} public float volume{get;set;} public float pitch{get;set;} public bool playOnAwake{get;set;} public void Play(){} public void PlayOneShot(AudioClip c,float v){} }
 public static class Handheld{ public static void Vibrate(){} }
 public class ScriptableObject:Object{ public static T CreateInstance<T>() where T:ScriptableObject=>null; }
 public class TextAsset:Object{public string text=>"";}
 public class Font:Object{}
 public static class Resources{ public static T Load<T>(string p) where T:Object=>null; }
 public static class Debug{public static void Log(object o){} public static void LogWarning(object o){} public static void LogException(Exception e){}}
 public static class Time{public static float unscaledDeltaTime; public static double realtimeSinceStartupAsDouble;}
 public static class Application{public static bool isFocused; public static string dataPath; public static string persistentDataPath; public static int targetFrameRate; public static RuntimePlatform platform;}
 public enum RuntimePlatform{WebGLPlayer,IPhonePlayer,Android}
 public static class PlayerPrefs{ public static float GetFloat(string k,float d)=>d; public static void SetFloat(string k,float v){} public static string GetString(string k,string d)=>d; public static void SetString(string k,string v){} public static void DeleteKey(string k){} public static void Save(){} }
 public static class Screen{ public static Rect safeArea; public static int width,height; }
 public struct Rect{ public float xMin,yMin,xMax,yMax,width,height; public Vector2 center=>default; }
 public struct Vector2{ public float x,y; public Vector2(float x,float y){this.x=x;this.y=y;} public static Vector2 Lerp(Vector2 a,Vector2 b,float t)=>a;
   public static Vector2 operator+(Vector2 a,Vector2 b)=>a; public static Vector2 operator-(Vector2 a,Vector2 b)=>a; public static Vector2 operator*(Vector2 a,float d)=>a; public float magnitude=>0; public static Vector2 zero=>default; }
 public struct Vector3{ public float x,y,z; public static implicit operator Vector2(Vector3 v)=>new Vector2(v.x,v.y); }
 public struct Vector2Int{ public Vector2Int(int x,int y){} }
 public struct Color{ public float r,g,b,a; public Color(float r,float g,float b,float a){this.r=r;this.g=g;this.b=b;this.a=a;} public static Color Lerp(Color a,Color b,float t)=>a; public static Color white=>default; }
 public class Display{} // as in Unity: a same-named type in our code is ambiguous
 public static class ColorUtility{ public static bool TryParseHtmlString(string s,out Color c){c=default;return false;} }
 public static class Mathf{ public const float PI=3.14159265f; public static float Sin(float v)=>0; public static float Cos(float v)=>0; public static int Max(int a,int b)=>a; public static float Clamp01(float v)=>v; public static int Min(int a,int b)=>a; public static float Min(float a,float b)=>a; public static float Max(float a,float b)=>a; public static float Clamp(float v,float a,float b)=>v; public static int Clamp(int v,int a,int b)=>v; public static int RoundToInt(float v)=>0; }
 public class SerializeField:Attribute{} public class MinAttribute:Attribute{public MinAttribute(float f){}}
 public enum RuntimeInitializeLoadType{AfterSceneLoad,BeforeSceneLoad}
 public class RuntimeInitializeOnLoadMethodAttribute:Attribute{public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType t){}}
}
namespace UnityEngine.UIElements {
 public enum PickingMode{Position,Ignore} public enum DisplayStyle{Flex,None} public enum Position{Relative,Absolute}
 public enum PanelScaleMode{ConstantPixelSize,ConstantPhysicalSize,ScaleWithScreenSize} public enum PanelScreenMatchMode{MatchWidthOrHeight,Shrink,Expand}
 public enum ArcDirection{Clockwise,CounterClockwise}
 public class StyleSheet:Object{} public class ThemeStyleSheet:StyleSheet{}
 public class PanelSettings:ScriptableObject{ public ThemeStyleSheet themeStyleSheet; public PanelScaleMode scaleMode; public Vector2Int referenceResolution; public PanelScreenMatchMode screenMatchMode; public float match; }
 public sealed class UIDocument:MonoBehaviour{ public PanelSettings panelSettings; public VisualElement rootVisualElement=>null; }
 public struct Length{ public static Length Percent(float v)=>default; public static implicit operator Length(float v)=>default; }
 public struct Translate{ public Translate(Length x,Length y){} }
 public struct StyleTranslate{ public StyleTranslate(Translate t){} }
 public struct Angle{ public static Angle Degrees(float v)=>default; }
 public struct StyleLength{ public static implicit operator StyleLength(float v)=>default; public static implicit operator StyleLength(Length v)=>default; }
 public struct StyleFloat{ public static implicit operator StyleFloat(float v)=>default; }
 public struct StyleColor{ public static implicit operator StyleColor(Color v)=>default; }
 public enum StyleKeyword{Undefined,Null,Auto,None,Initial}
 public struct StyleEnum<T> where T:struct,IConvertible{ public static implicit operator StyleEnum<T>(T v)=>default; public static implicit operator StyleEnum<T>(StyleKeyword k)=>default; }
 public interface IStyle{ StyleFloat opacity{get;set;} StyleLength width{get;set;} StyleLength height{get;set;} StyleTranslate translate{get;set;} StyleEnum<DisplayStyle> display{get;set;} StyleColor backgroundColor{get;set;}
   StyleLength left{get;set;} StyleLength top{get;set;} StyleEnum<Position> position{get;set;} StyleLength paddingTop{get;set;} StyleLength paddingBottom{get;set;} StyleLength paddingLeft{get;set;} StyleLength paddingRight{get;set;} StyleFloat flexGrow{get;set;} StyleColor color{get;set;} }
 public class VisualElementStyleSheetSet{ public void Add(StyleSheet s){} }
 public delegate void EventCallback<in T>(T evt);
 public interface IEventHandler{}
 public class EventBase{ public void StopPropagation(){} } 
 public class PointerEventBase<T>:EventBase{ public Vector3 localPosition=>default; public int pointerId=>0; }
 public sealed class WheelEvent:EventBase{ public Vector3 delta=>default; }
 public sealed class PointerDownEvent:PointerEventBase<PointerDownEvent>{} public sealed class PointerMoveEvent:PointerEventBase<PointerMoveEvent>{} public sealed class PointerUpEvent:PointerEventBase<PointerUpEvent>{}
 public static class PointerCaptureHelper{ public static void CapturePointer(this IEventHandler h,int id){} public static void ReleasePointer(this IEventHandler h,int id){} }
 public class Painter2D{ public Color strokeColor,fillColor; public float lineWidth; public void BeginPath(){} public void MoveTo(Vector2 p){} public void LineTo(Vector2 p){}
   public void Arc(Vector2 c,float r,Angle a,Angle b,ArcDirection d=ArcDirection.Clockwise){} public void Stroke(){} public void Fill(){}
   public void ClosePath(){} public void QuadraticCurveTo(Vector2 c,Vector2 p){} }
 public interface IVisualElementScheduledItem{ IVisualElementScheduledItem StartingIn(long ms); }
 public interface IVisualElementScheduler{ IVisualElementScheduledItem Execute(Action a); }
 public class MeshGenerationContext{ public Painter2D painter2D=>null; }
 public class VisualElement:Focusable{
   public IStyle style=>null; public PickingMode pickingMode{get;set;} public int childCount=>0; public VisualElement this[int i]=>null;
   public IVisualElementScheduler schedule=>null; public Rect contentRect=>default; public Action<MeshGenerationContext> generateVisualContent{get;set;} public VisualElementStyleSheetSet styleSheets=>null;
   public void Add(VisualElement c){} public void Insert(int i, VisualElement c){} public void Remove(VisualElement c){} public void RemoveAt(int i){} public void Clear(){} public void AddToClassList(string c){} public void RemoveFromClassList(string c){}
   public bool ClassListContains(string c)=>false; public void EnableInClassList(string c,bool e){} public void SetEnabled(bool e){} public void MarkDirtyRepaint(){}
   public void RegisterCallback<T>(EventCallback<T> cb) where T:EventBase{} public Rect worldBound=>default; }
 public static class VisualElementExtensions{ public static Vector2 WorldToLocal(this VisualElement e,Vector2 p)=>p; }
 public class Focusable:CallbackEventHandler{ public bool focusable{get;set;} public void Focus(){} }
 public class CallbackEventHandler:IEventHandler{}
 public class TextElement:VisualElement{ public string text{get;set;} }
 public class Label:TextElement{ public Label(){} public Label(string t){} }
 public class Button:TextElement{ public event Action clicked; public Button(){} }
 public class ScrollView:VisualElement{}
}
namespace UnityEditor.Build { public struct NamedBuildTarget{ public static readonly NamedBuildTarget Android=default, iOS=default; } }
namespace UnityEditor.Build.Reporting { public enum BuildResult{Unknown,Succeeded,Failed,Cancelled} public class BuildSummary{ public BuildResult result; public ulong totalSize; public int totalErrors; } public class BuildReport{ public BuildSummary summary=>null; } }
namespace UnityEditor.SceneManagement { public enum NewSceneSetup{EmptyScene,DefaultGameObjects} public enum NewSceneMode{Single,Additive}
 public static class EditorSceneManager{ public static UnityEngine.SceneManagement.Scene NewScene(NewSceneSetup s,NewSceneMode m)=>default; public static bool SaveScene(UnityEngine.SceneManagement.Scene s,string p)=>true; } }
namespace UnityEngine.SceneManagement { public struct Scene{} }
namespace UnityEditor {
 public enum BuildTarget{Android,iOS,WebGL,StandaloneLinux64} [System.Flags] public enum BuildOptions{None=0}
 public enum UIOrientation{Portrait,LandscapeLeft} public enum WebGLCompressionFormat{Brotli,Gzip,Disabled}
 public struct BuildPlayerOptions{ public string[] scenes; public string locationPathName; public BuildTarget target; public BuildOptions options; }
 public static class BuildPipeline{ public static Build.Reporting.BuildReport BuildPlayer(BuildPlayerOptions o)=>null; }
 public static class EditorUserBuildSettings{ public static BuildTarget activeBuildTarget; }
 public static class EditorApplication{ public static void Exit(int code){} }
 public class EditorBuildSettingsScene{ public EditorBuildSettingsScene(string path,bool enabled){} }
 public static class EditorBuildSettings{ public static EditorBuildSettingsScene[] scenes; }
 public static class PlayerSettings{ public static string companyName, productName; public static UIOrientation defaultInterfaceOrientation;
   public static void SetApplicationIdentifier(Build.NamedBuildTarget t,string id){}
   public static class WebGL{ public static WebGLCompressionFormat compressionFormat; } }
 public class MenuItem:System.Attribute{public MenuItem(string s){}} public class InitializeOnLoadMethodAttribute:System.Attribute{}
 public static class AssetDatabase{public static void ImportAsset(string s){}}
}
namespace UnityEngine.Rendering { public static class SplashScreen { public static bool isFinished => true; } }

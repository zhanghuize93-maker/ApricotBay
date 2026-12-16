using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class BaySetup {
    const string scene="Assets/_Project/Scenes/Farm.unity";
    public static void Create(){
        var renderer=ScriptableObject.CreateInstance<UniversalRendererData>();
        AssetDatabase.CreateAsset(renderer,"Assets/_Project/Renderer.asset");
        var pipeline=UniversalRenderPipelineAsset.Create(renderer);
        AssetDatabase.CreateAsset(pipeline,"Assets/_Project/BayURP.asset");
        GraphicsSettings.defaultRenderPipeline=pipeline;
        QualitySettings.renderPipeline=pipeline;
        PlayerSettings.productName="Apricot Bay";
        PlayerSettings.companyName="Bay Studio";
        var world=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        var cam=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>();
        cam.tag="MainCamera";cam.clearFlags=CameraClearFlags.SolidColor;cam.nearClipPlane=.05f;
        cam.fieldOfView=48;
        var sun=new GameObject("Sun").AddComponent<Light>();
        sun.type=LightType.Directional;sun.shadows=LightShadows.Soft;
        sun.color=new Color(1,.93f,.81f);
        RenderSettings.ambientMode=AmbientMode.Flat;
        RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Linear;
        RenderSettings.fogStartDistance=11;RenderSettings.fogEndDistance=40;
        var game=new GameObject("Apricot Bay").AddComponent<Bay>();
        EditorSceneManager.SaveScene(world,scene);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scene,true)};
        AssetDatabase.SaveAssets();
        var d=new Harvest();
        for(int i=0;i<2;i++){
            for(int j=0;j<3;j++)d.Work(d.plots[i],i,game.crops);
            d=JsonUtility.FromJson<Harvest>(JsonUtility.ToJson(d));
            d.Morning();
            if(i==1){
                if(d.plots[i].Ready(game.crops))throw new System.Exception();
                d.Work(d.plots[i],i,game.crops);d.Morning();
            }
            d.Work(d.plots[i],i,game.crops);
        }
        d.Trade(game.crops);
        if(d.coins!=28)throw new System.Exception();
        Debug.Log("BAY TEST OK");
    }
    [MenuItem("Bay/Build Windows")]
    public static void Build(){
        if(!AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/Clay.mat")){
            System.IO.Directory.CreateDirectory("Assets/Resources");
            AssetDatabase.Refresh();
            AssetDatabase.CreateAsset(new Material(Shader.Find("Universal Render Pipeline/Lit")),"Assets/Resources/Clay.mat");
        }
        var report=BuildPipeline.BuildPlayer(new[]{scene},"Build/ApricotBay.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Build failed");
    }
}


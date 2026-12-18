using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using GreenFields.Core;
using Object = UnityEngine.Object;

namespace GreenFields.Editor
{
    public static class BuildFarm
    {
        const string Root="Assets/_Project/";
        static readonly string[] Scenes={"Boot","MainMenu","CharacterSelect","Farm"};
        static string ScenePath(string name) => Root+"Scenes/"+name+".unity";

        static T Asset<T>(string name) where T:ScriptableObject
        {
            var path=Root+"Data/"+name+".asset";
            var value=AssetDatabase.LoadAssetAtPath<T>(path);
            if (value) return value;
            value=ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(value,path);
            return value;
        }

        [MenuItem("Green Fields/Prepare project")]
        public static void Prepare()
        {
            PlayerSettings.companyName="GreenFields";
            PlayerSettings.productName="Đồng Xanh";
            PlayerSettings.runInBackground=true;
            PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.template="PROJECT:Fields";
            var settings=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
            var input=settings.FindProperty("activeInputHandler");
            if(input!=null) input.intValue=1;
            settings.ApplyModifiedPropertiesWithoutUndo();

            var renderer=Asset<UniversalRendererData>("Renderer");
            var pipeline=Asset<UniversalRenderPipelineAsset>("Pipeline");
            var asset=new SerializedObject(pipeline);
            asset.FindProperty("m_SoftShadowsSupported").boolValue=true;
            var list=asset.FindProperty("m_RendererDataList");
            list.arraySize=1;
            list.GetArrayElementAtIndex(0).objectReferenceValue=renderer;
            asset.ApplyModifiedPropertiesWithoutUndo();
            pipeline.msaaSampleCount=2;
            pipeline.shadowDistance=40;
            pipeline.shadowCascadeCount=2;
            pipeline.supportsHDR=false;
            GraphicsSettings.defaultRenderPipeline=pipeline;
            QualitySettings.renderPipeline=pipeline;
            var cfg=Asset<FarmConfig>("Farm");
            var players=new GameObject[2];
            for(int i=0;i<2;i++)
            {
                var model=new GameObject(i==0?"Player_Male":"Player_Female");
                FarmerRig.Bind(model);
                var farmer=new SerializedObject(model.AddComponent<Farmer>());
                farmer.FindProperty("braid").boolValue=i==1;
                farmer.ApplyModifiedPropertiesWithoutUndo();
                players[i]=PrefabUtility.SaveAsPrefabAsset(model,Root+"Prefabs/"+model.name+".prefab");
                Object.DestroyImmediate(model);
            }
            cfg.Configure(JsonUtility.FromJson<Balance>(File.ReadAllText(Root+"Data/Balance.json")),
                AssetDatabase.LoadAssetAtPath<InputActionAsset>(Root+"Data/Controls.inputactions"),
                AssetDatabase.LoadAssetAtPath<Font>(Root+"Art/DejaVuSans.ttf"),
                Shader.Find("Universal Render Pipeline/Lit"),players);
            var panel=Asset<PanelSettings>("Panel");
            panel.themeStyleSheet=AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(Root+"Art/Farm.tss");
            panel.scaleMode=PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution=new Vector2Int(1280,720);
            panel.screenMatchMode=PanelScreenMatchMode.Expand;
            foreach(var obj in new Object[]{cfg,panel,renderer,pipeline}) EditorUtility.SetDirty(obj);
            AssetDatabase.SaveAssets();
            foreach(var name in Scenes)
            {
                var scene=File.Exists(ScenePath(name)) ? EditorSceneManager.OpenScene(ScenePath(name))
                    : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                var go=scene.GetRootGameObjects().FirstOrDefault(x=>x.GetComponent<GameBootstrap>()) ?? new GameObject(name);
                var document=go.GetComponent<UIDocument>() ?? go.AddComponent<UIDocument>();
                document.panelSettings=Asset<PanelSettings>("Panel");
                var game=new SerializedObject(go.GetComponent<GameBootstrap>() ?? go.AddComponent<GameBootstrap>());
                cfg=Asset<FarmConfig>("Farm");
                game.FindProperty("config").objectReferenceValue=cfg;
                game.ApplyModifiedPropertiesWithoutUndo();
                EditorSceneManager.SaveScene(scene,ScenePath(name));
            }
            EditorBuildSettings.scenes=Scenes.Select(n=>new EditorBuildSettingsScene(ScenePath(n),true)).ToArray();
            EditorSceneManager.OpenScene(ScenePath("Boot"));
            AssetDatabase.SaveAssets();
        }

        [MenuItem("Green Fields/Build Web")]
        public static void Web()
        {
            Prepare();
            var report=BuildPipeline.BuildPlayer(Scenes.Select(ScenePath).ToArray(),"Builds/Web",
                BuildTarget.WebGL,BuildOptions.None);
            if(report.summary.result!=BuildResult.Succeeded)
                throw new Exception("Web build failed: "+report.summary.totalErrors);
        }
    }
}

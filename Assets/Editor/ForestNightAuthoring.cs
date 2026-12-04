using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

[InitializeOnLoad]
internal static class ForestNightAuthoring
{
    const string ScenePath="Assets/GameScenes/ScaryForest.unity";
    const string Folder="Assets/GameScenes/ScaryForest/";
    const string Scratch="Library/ForestNightReview/";
    static readonly Vector3[] Eyes={new Vector3(7.43f,1.6f,14.4f),new Vector3(9.1f,1.6f,4.0f),new Vector3(1.0f,1.6f,-14.5f),new Vector3(16f,1.6f,-26.2f),new Vector3(14.4f,1.6f,-35f)};
    static readonly Vector3[] Ahead={new Vector3(9.7f,1.55f,5),new Vector3(2.5f,1.3f,-3.3f),new Vector3(12.6f,1.4f,-23),new Vector3(14.0f,1.3f,-34.2f),new Vector3(16,1.5f,-42)};
    static ForestNightAuthoring(){EditorApplication.update+=Tick;}
    static void Note(string message){File.AppendAllText(Scratch+"progress.txt",message+"\n");}
    static void Tick(){
        if(EditorApplication.isPlaying && SessionState.GetBool("ForestNightPlayCheck",false) && Time.timeSinceLevelLoad>3){
            SessionState.SetBool("ForestNightPlayCheck",false);
            try {
                var fog=GameObject.Find("Violet ground mist");var systems=fog.GetComponentsInChildren<ParticleSystem>();
                foreach(var ps in systems){var buf=new ParticleSystem.Particle[6];int n=ps.GetParticles(buf);Note("Play "+ps.name+" running="+ps.isPlaying+" alive="+n+" velocity="+(n>0?buf[0].totalVelocity.ToString("F3"):"none"));}
                var tp=Object.FindFirstObjectByType<TeleportSurface>();var dest=GameObject.Find("Cube (7)");Note("Play teleport collider enabled="+tp.GetComponent<Collider>().enabled+" objective present="+(dest!=null));
                Snapshot("play");
            }catch(Exception e){Note(e.ToString());}
            EditorApplication.isPlaying=false;return;
        }
        if(EditorApplication.isUpdating||EditorApplication.isCompiling||EditorApplication.isPlayingOrWillChangePlaymode||Lightmapping.isRunning)return;
        if(!File.Exists(Scratch+"action"))return;
        var action=File.ReadAllText(Scratch+"action").Trim();File.Delete(Scratch+"action");
        try {
            var sc=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if(sc.path!=ScenePath)throw new Exception("Different active scene "+sc.path);
            if(action=="apply"){
                if(sc.isDirty)throw new Exception("Active scene has unsaved changes");
                Snapshot("before");Apply();Save();Bake();
            }else if(action=="inspect"){Snapshot("night");}
            else if(action=="soften"){
                var lights=GameObject.Find("Moonlit forest").GetComponentsInChildren<Light>();
                foreach(var light in lights){
                    if(light.type==LightType.Directional){light.intensity=.33f;light.color=new Color(.53f,.68f,.94f);continue;}
                    var look=light.transform.forward;light.transform.position+=look*1.6f+Vector3.up*1.45f;
                    light.intensity*=light.name=="Far bend"?.30f:.32f;light.range=16f;light.shadowRadius=1.1f;
                    if(light.name=="Clearing threshold"||light.name=="Exit trail")light.type=LightType.Point;
                    else{light.spotAngle=106;light.innerSpotAngle=20;}
                }
                RenderSettings.ambientSkyColor=new Color(.245f,.278f,.39f);RenderSettings.ambientEquatorColor=new Color(.145f,.16f,.225f);
                var fog=GameObject.Find("Violet ground mist");
                foreach(var ps in fog.GetComponentsInChildren<ParticleSystem>()){
                    ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
                    var main=ps.main;main.startSizeY=new ParticleSystem.MinMaxCurve(.75f,1.23f);
                    main.startColor=new ParticleSystem.MinMaxGradient(new Color(.54f,.39f,.79f,.29f),new Color(.72f,.52f,.91f,.40f));
                    ps.transform.position+=Vector3.up*.39f;
                    if(ps.name=="Birch hollow")ps.transform.position+=new Vector3(.3f,0,1.2f);
                }
                Save();Bake();
            }else if(action=="finalize"){
                var fog=GameObject.Find("Violet ground mist");
                var systems=fog.GetComponentsInChildren<ParticleSystem>();
                var template=Object.Instantiate(systems[0].gameObject);
                template.name="Violet Mist Bank";template.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
                var prefab=PrefabUtility.SaveAsPrefabAsset(template,Folder+"Violet Mist Bank.prefab");Object.DestroyImmediate(template);
                foreach(var source in systems){
                    var clone=(GameObject)PrefabUtility.InstantiatePrefab(prefab,fog.transform);
                    clone.name=source.name;clone.transform.localPosition=source.transform.localPosition;
                    var ps=clone.GetComponent<ParticleSystem>();ps.randomSeed=source.randomSeed;var v=ps.velocityOverLifetime;v.x=source.velocityOverLifetime.x;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(clone);PrefabUtility.RecordPrefabInstancePropertyModifications(clone.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(ps);
                    Object.DestroyImmediate(source.gameObject);
                }
                var book=GameObject.Find("mesh").GetComponentInChildren<MeshRenderer>();
                var old=book.sharedMaterial;var mat=new Material(Shader.Find("glTF/Unlit")){name="Narration book - moonlight"};
                mat.SetTexture("baseColorTexture",old.mainTexture);mat.SetTextureScale("baseColorTexture",old.mainTextureScale);mat.SetTextureOffset("baseColorTexture",old.mainTextureOffset);
                mat.SetColor("baseColorFactor",new Color(.57f,.62f,.76f));AssetDatabase.AddObjectToAsset(mat,Folder+"Forest Night Materials.mat");book.sharedMaterial=mat;PrefabUtility.RecordPrefabInstancePropertyModifications(book);
                foreach(var l in GameObject.Find("Moonlit forest").GetComponentsInChildren<Light>())
                    if(l.name=="First bend"||l.name=="Far bend"||l.name=="Across the clearing")l.intensity*=1.28f;
                var settings=Lightmapping.lightingSettings;settings.lightmapCompression=LightmapCompression.HighQuality;EditorUtility.SetDirty(settings);
                Save();Bake();
            }else if(action=="playcheck"){
                SessionState.SetBool("ForestNightPlayCheck",true);EditorApplication.isPlaying=true;
            }else if(action=="motion"){
                var fog=GameObject.Find("Violet ground mist");
                var systems=fog.GetComponentsInChildren<ParticleSystem>();
                foreach(var ps in systems){ps.Simulate(16f,true,true);var buffer=new ParticleSystem.Particle[6];var n=ps.GetParticles(buffer);var a=buffer[0].position;ps.Simulate(.5f,true,false);int m=ps.GetParticles(buffer);
                    Note(ps.name+": "+n+"/"+m+" particles; first moved "+Vector3.Distance(a,buffer[0].position).ToString("F3")+" m in 0.5 s; prewarm="+ps.main.prewarm+" playOnAwake="+ps.main.playOnAwake);}
                fog.SetActive(false);try{Snapshot("without-mist");}finally{fog.SetActive(true);}
            }else if(action=="bake"){Save();Bake();}
        }catch(Exception e){Note(e.ToString());}
    }
    static void Save(){var sc=UnityEngine.SceneManagement.SceneManager.GetActiveScene();EditorSceneManager.MarkSceneDirty(sc);AssetDatabase.SaveAssets();if(!EditorSceneManager.SaveScene(sc))throw new Exception("Save failed");}
    static void Bake(){Lightmapping.bakeCompleted+=Completed;if(!Lightmapping.BakeAsync()){Lightmapping.bakeCompleted-=Completed;throw new Exception("Bake did not start");}Note("Baking forest night");}
    static void Completed(){Lightmapping.bakeCompleted-=Completed;EditorApplication.delayCall+=()=>{try{Save();Snapshot("night");Note("Baked "+string.Join(", ",LightmapSettings.lightmaps.Select(x=>x.lightmapColor.width+"x"+x.lightmapColor.height)));}catch(Exception e){Note(e.ToString());}};}
    static void Snapshot(string tag){
        var cameraGO=new GameObject("Inspection camera",typeof(Camera));cameraGO.hideFlags=HideFlags.HideAndDontSave;
        var cam=cameraGO.GetComponent<Camera>();cam.enabled=false;cam.stereoTargetEye=StereoTargetEyeMask.None;cam.fieldOfView=66;cam.nearClipPlane=.1f;
        var rt=RenderTexture.GetTemporary(900,540,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);var prev=RenderTexture.active;cam.targetTexture=rt;
        var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
        try{
            var fx=GameObject.Find("Violet ground mist");
            if(fx)foreach(var p in fx.GetComponentsInChildren<ParticleSystem>())p.Simulate(16f,true,true);
            for(int i=0;i<Eyes.Length;i++){cameraGO.transform.position=Eyes[i];cameraGO.transform.LookAt(Ahead[i]);cam.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);tex.Apply();File.WriteAllBytes(Scratch+tag+"-"+i+".jpg",tex.EncodeToJPG(94));}
        }finally{cam.targetTexture=null;RenderTexture.active=prev;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(tex);Object.DestroyImmediate(cameraGO);}
    }
    static void Apply(){
        var model=GameObject.Find("scary_forest");var originals=model.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        var parent=new GameObject("Moonlit forest");
        Material first=null;
        foreach(var src in originals.OrderBy(r=>r.name)){
            if(!src.enabled||!src.gameObject.activeInHierarchy)continue;
            int id=int.Parse(src.name.Substring("Object_".Length));var old=src.sharedMaterial;
            bool sky=id<=12;bool paintedShadow=id==20||id==29;
            Material mat;
            if(sky||paintedShadow){
                mat=new Material(old);mat.SetColor("baseColorFactor",sky?new Color(.44f,.56f,.76f):new Color(.54f,.62f,.78f));
            }else{
                mat=new Material(Shader.Find("glTF/PbrMetallicRoughness"));
                mat.SetTexture("baseColorTexture",old.GetTexture("baseColorTexture"));
                mat.SetTextureScale("baseColorTexture",old.GetTextureScale("baseColorTexture"));mat.SetTextureOffset("baseColorTexture",old.GetTextureOffset("baseColorTexture"));
                mat.SetColor("baseColorFactor",new Color(.86f,.91f,1));mat.SetFloat("metallicFactor",0);mat.SetFloat("roughnessFactor",1);
                mat.SetFloat("_CullMode",0);mat.doubleSidedGI=true;
                if(old.renderQueue>=2450){mat.SetFloat("_Mode",1);mat.SetFloat("alphaCutoff",.38f);mat.EnableKeyword("_ALPHATEST_ON");mat.SetOverrideTag("RenderType","TransparentCutout");mat.renderQueue=2450;}
            }
            mat.name=src.name+" - "+(sky?"Distant woodland":paintedShadow?"Painted shadow":"Moonlight");
            if(!first){first=mat;AssetDatabase.CreateAsset(mat,Folder+"Forest Night Materials.mat");}else AssetDatabase.AddObjectToAsset(mat,first);
            if(sky||paintedShadow){src.sharedMaterial=mat;src.shadowCastingMode=ShadowCastingMode.Off;PrefabUtility.RecordPrefabInstancePropertyModifications(src);continue;}
            if(src.sharedMesh.uv2.Length!=src.sharedMesh.vertexCount)throw new Exception("Missing bake UV on "+src.name);
            var stat=new GameObject("Moonlit surface",typeof(MeshFilter),typeof(MeshRenderer));stat.transform.SetParent(src.transform,false);
            var pose=src.transform.worldToLocalMatrix*src.bones[1].localToWorldMatrix*src.sharedMesh.bindposes[1];
            stat.transform.SetLocalPositionAndRotation(pose.GetColumn(3),pose.rotation);stat.transform.localScale=pose.lossyScale;
            stat.GetComponent<MeshFilter>().sharedMesh=src.sharedMesh;
            var r=stat.GetComponent<MeshRenderer>();r.sharedMaterial=mat;r.receiveGI=ReceiveGI.Lightmaps;r.scaleInLightmap=id==14||id==15?1.15f:(id>=27?.55f:.82f);
            r.reflectionProbeUsage=ReflectionProbeUsage.Off;r.shadowCastingMode=ShadowCastingMode.TwoSided;
            GameObjectUtility.SetStaticEditorFlags(stat,StaticEditorFlags.ContributeGI|StaticEditorFlags.BatchingStatic|StaticEditorFlags.OccludeeStatic);
            src.enabled=false;PrefabUtility.RecordPrefabInstancePropertyModifications(src);
        }
        RenderSettings.skybox=AssetDatabase.LoadAssetAtPath<Material>("Assets/Fantasy Skybox FREE/Panoramics/FS002/FS002_Night_Moonless.mat");
        RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.20f,.24f,.36f);RenderSettings.ambientEquatorColor=new Color(.115f,.135f,.205f);RenderSettings.ambientGroundColor=new Color(.067f,.064f,.105f);RenderSettings.ambientIntensity=1;
        RenderSettings.reflectionIntensity=.1f;RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.029f;RenderSettings.fogColor=new Color(.067f,.085f,.155f);
        var moon=GameObject.Find("Point light").GetComponent<Light>();moon.name="Moon through the canopy";moon.type=LightType.Directional;moon.transform.SetParent(parent.transform,true);moon.transform.rotation=Quaternion.Euler(32,-56,0);
        moon.color=new Color(.51f,.69f,1);moon.intensity=.40f;moon.lightmapBakeType=LightmapBakeType.Baked;moon.shadows=LightShadows.Soft;moon.shadowAngle=3;RenderSettings.sun=moon;
        Pool(parent,"First bend",new Vector3(5,5,8),new Vector3(9,.1f,4),3.7f,70,new Color(.50f,.72f,1));
        Pool(parent,"Clearing threshold",new Vector3(1,4.8f,1),new Vector3(2.2f,.15f,-3.2f),3.6f,72,new Color(.66f,.66f,1));
        Pool(parent,"Across the clearing",new Vector3(-2,6,-14),new Vector3(3,.2f,-16),3.0f,81,new Color(.47f,.65f,.94f));
        Pool(parent,"Far bend",new Vector3(11,5.5f,-21),new Vector3(15.7f,.15f,-25.5f),5.2f,79,new Color(.53f,.76f,1));
        Pool(parent,"Exit trail",new Vector3(18,4.5f,-35),new Vector3(15,.1f,-39),3.9f,72,new Color(.65f,.68f,1));
        var settings=Lightmapping.lightingSettings;settings.bakedGI=true;settings.realtimeGI=false;settings.directionalityMode=LightmapsMode.NonDirectional;settings.lightmapResolution=9;settings.lightmapMaxSize=1024;
        settings.directSampleCount=64;settings.indirectSampleCount=96;settings.environmentSampleCount=64;settings.maxBounces=2;settings.ao=true;settings.aoMaxDistance=1.15f;settings.aoExponentIndirect=.9f;settings.aoExponentDirect=.25f;
        EditorUtility.SetDirty(settings);
        MakeMist(parent);DynamicGI.UpdateEnvironment();
    }
    static void Pool(GameObject parent,string name,Vector3 position,Vector3 aim,float energy,float angle,Color color){
        var light=new GameObject(name,typeof(Light)).GetComponent<Light>();light.transform.SetParent(parent.transform,false);light.transform.position=position;light.transform.LookAt(aim);
        light.type=LightType.Spot;light.spotAngle=angle;light.innerSpotAngle=angle*.38f;light.intensity=energy;light.range=16;light.color=color;light.lightmapBakeType=LightmapBakeType.Baked;light.shadows=LightShadows.Soft;light.shadowRadius=.70f;
    }
    static void MakeMist(GameObject p){
        var art=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"Forest Mist.png");
        var shader=Shader.Find("Legacy Shaders/Particles/Alpha Blended");if(!art||!shader)throw new Exception("Mist texture/shader missing");
        var material=new Material(shader){name="Violet mist",mainTexture=art};AssetDatabase.CreateAsset(material,Folder+"Violet Mist.mat");
        var group=new GameObject("Violet ground mist");group.transform.SetParent(p.transform,false);
        var positions=new[]{new Vector3(3.4f,.55f,5.4f),new Vector3(-6.3f,.6f,-11f),new Vector3(11.4f,.58f,-27.5f)};
        var names=new[]{"Birch hollow","Clearing hollow","Beyond the bend"};
        for(int i=0;i<positions.Length;i++){
            var go=new GameObject(names[i]);go.transform.SetParent(group.transform,false);go.transform.position=positions[i];
            var ps=go.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);ps.useAutoRandomSeed=false;ps.randomSeed=(uint)(411+i*71);
            var main=ps.main;main.loop=true;main.prewarm=true;main.playOnAwake=true;main.duration=14;main.startLifetime=new ParticleSystem.MinMaxCurve(9,13);main.startSpeed=0;main.startSize3D=true;
            main.startSizeX=new ParticleSystem.MinMaxCurve(4.4f,6.6f);main.startSizeY=new ParticleSystem.MinMaxCurve(.65f,1.12f);main.startSizeZ=1;
            main.startColor=new ParticleSystem.MinMaxGradient(new Color(.54f,.34f,.78f,.21f),new Color(.68f,.47f,.88f,.30f));main.maxParticles=6;main.cullingMode=ParticleSystemCullingMode.Automatic;
            var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Box;shape.scale=new Vector3(2.6f,.28f,2.1f);
            var e=ps.emission;e.rateOverTime=.43f;
            var velocity=ps.velocityOverLifetime;velocity.enabled=true;velocity.space=ParticleSystemSimulationSpace.World;velocity.x=.09f*(i%2==0?1:-1);velocity.y=.015f;velocity.z=-.055f;
            var col=ps.colorOverLifetime;col.enabled=true;var g=new Gradient();g.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(1,.32f),new GradientAlphaKey(.85f,.63f),new GradientAlphaKey(0,1)});col.color=g;
            var r=ps.GetComponent<ParticleSystemRenderer>();r.sharedMaterial=material;r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;
            ConfigureWorldMist(ps);
        }
    }
    static void ConfigureWorldMist(ParticleSystem system)
    {
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(Folder + "Forest Mist Wisp.asset");
        if (!mesh) throw new InvalidOperationException("Missing forest mist wisp mesh.");

        var main = system.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startSizeZ = new ParticleSystem.MinMaxCurve(6.5f, 9.5f);
        main.startRotation3D = true;
        main.startRotationY = new ParticleSystem.MinMaxCurve(-.32f, .32f);

        var renderer = system.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Mesh;
        renderer.mesh = mesh;
        renderer.alignment = ParticleSystemRenderSpace.World;
        renderer.allowRoll = false;
        renderer.enableGPUInstancing = false;
    }
}




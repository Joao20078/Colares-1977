using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Colares.EditorTools
{
    public static class Immersion149
    {
        const string Source = "Assets/Colares/Generated/RC1472/Colares_RC1472.unity";
        public const string Destination = "Assets/Scenes/Colares_RC149.unity";
        const string Art = "Assets/Colares/Art/RC149/";

        // Each historical step saves its own scene copy. Resume from the last
        // existing copy instead of adding a second set of houses or paths.
        static void Recover(string suffix, Action apply)
        {
            string path = $"Assets/Colares/Generated/RC{suffix}/Colares_RC{suffix}.unity";
            if (!File.Exists(path)) apply();
            if (SceneManager.GetActiveScene().path != path)
                EditorSceneManager.OpenScene(path);
        }

        static Transform InstallMesh(Transform parent, string model, Material material,
            Vector3 center, Vector3 size)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Art + model + ".obj");
            var mesh = asset.GetComponentInChildren<MeshFilter>().sharedMesh;
            var bounds = mesh.bounds;
            var scale = new Vector3(size.x / bounds.size.x, size.y / bounds.size.y, size.z / bounds.size.z);
            var part = new GameObject(model);
            part.transform.SetParent(parent, false);
            part.transform.localScale = scale;
            part.transform.localPosition = center - Vector3.Scale(bounds.center, scale);
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            part.AddComponent<MeshRenderer>().sharedMaterial = material;
            return part.transform;
        }

        public static void Prepare()
        {
            if (File.Exists(Destination))
                throw new InvalidOperationException("A cena RC149 já existe. Use Verify para conferi-la.");
            EditorSceneManager.OpenScene(Source);
            Recover("148", Residential148.Run);
            Recover("1481", ResidentialLayout1481.Run);
            Recover("1482", RoofPorch1482.Run);
            Recover("1483", Street1483.Run);
            var scene = SceneManager.GetActiveScene();
            var originalDoor = Object.FindFirstObjectByType<HouseDoor91>();
            if (!originalDoor) throw new InvalidDataException("Porta articulada de referência ausente.");
            int porches = 0, gardens = 0, lamps = 0;
            var leaves = AssetDatabase.LoadAssetAtPath<Material>(
                "Assets/Colares/Generated/RC1183/Garden leaves.mat");
            if (!leaves) throw new InvalidDataException("Material da horta ausente.");
            foreach (var root in scene.GetRootGameObjects())
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == "Front fascia" && t.parent.name == "RC1482 Porch")
                {
                    var house = t.parent.parent;
                    int index = int.Parse(house.name.Substring("Residencia norte ".Length));
                    foreach (string name in new[] { "Sloped porch roof", "Porch fascia" })
                    {
                        var prior = house.Find("RC116 Facade/" + name);
                        if (prior) prior.gameObject.SetActive(false);
                    }
                    if (!house.GetComponentInChildren<HouseDoor91>(true))
                    {
                        var lintel = house.Find("Door lintel");
                        var floor = house.Find("Floor");
                        var door = Object.Instantiate(originalDoor, house, false);
                        door.name = "Door hinge";
                        door.transform.localRotation = Quaternion.identity;
                        door.transform.localPosition = new Vector3(-.66f,
                            floor.localPosition.y + floor.localScale.y * .5f + .035f,
                            lintel.localPosition.z - .16f);
                        door.transform.localScale = new Vector3(1.32f / 1.58f,.99f,1);
                    }
                    InstallMesh(t.parent, "Lambrequim" + (1 + index % 6),
                        t.GetComponent<Renderer>().sharedMaterial,
                        t.localPosition + new Vector3(0, -.14f, -.09f),
                        new Vector3(t.localScale.x, .35f, .06f));
                    porches++;
                }
                if (t.name == "Garden bed" && t.parent.name.StartsWith("Rear yard "))
                {
                    InstallMesh(t.parent, "Horta", leaves, new Vector3(0,.36f,0),
                        new Vector3(1.48f,.4f,.88f));
                    gardens++;
                }
                if (t.TryGetComponent<Light>(out var light) && light.type == LightType.Point &&
                    (t.name.Contains("lamp", StringComparison.OrdinalIgnoreCase) ||
                     t.name.Contains("lantern", StringComparison.OrdinalIgnoreCase)) &&
                    !t.GetComponentInParent<FoundationPlayer>())
                {
                    light.color = new Color(1f,.73f,.46f);
                    light.intensity = Mathf.Min(light.intensity,1.65f);
                    light.range = Mathf.Min(light.range,6.5f);
                    lamps++;
                }
            }
            if (porches < 6 || gardens == 0) throw new InvalidDataException($"Varandas {porches}, hortas {gardens}");
            if (!EditorSceneManager.SaveScene(scene, Destination, true)) throw new IOException(Destination);
            Debug.Log($"RC149: {porches} varandas, {gardens} hortas, {lamps} luzes.");
            Verify();
        }

        public static void Verify()
        {
            var scene = EditorSceneManager.OpenScene(Destination);
            var all = scene.GetRootGameObjects().SelectMany(root =>
                root.GetComponentsInChildren<Transform>(true)).ToArray();
            int missing = all.Sum(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));
            int materials = all.Select(t => t.GetComponent<Renderer>()).Where(r => r)
                .Sum(r => r.sharedMaterials.Count(m => !m || !m.shader || m.shader.name == "Hidden/InternalErrorShader"));
            int players = all.Count(t => t.gameObject.activeInHierarchy && t.GetComponent<FoundationPlayer>());
            int doors = all.Count(t => t.GetComponent<HouseDoor91>() && t.Find("Door") && t.Find("Door").GetComponent<Collider>());
            Debug.Log($"RC149 audit: {all.Length} transforms, {missing} missing scripts, {materials} invalid materials, {players} players, {doors} hinged doors");
            if (missing + materials != 0 || players != 1 || doors == 0) throw new InvalidDataException("Falha na auditoria RC149.");
        }

        [MenuItem("Colares/RC149.0 - Abrir vila integrada")]
        static void OpenVillage()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(Destination);
        }

        static void Bank(Transform group, BoxCollider terrain, Vector3 a, Vector3 b,
            Vector3 outward, float waterHeight, Material material)
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            var uv = new List<Vector2>();
            int steps = Mathf.CeilToInt(Vector3.Distance(a,b) / 2f);
            int previous = -1;
            for (int i = 0; i <= steps; i++)
            {
                var p = Vector3.Lerp(a,b,(float)i/steps);
                if (Physics.Raycast(p + outward * 2 + Vector3.up * 4, Vector3.down,
                    out var hit, 5) && hit.collider != terrain)
                {
                    previous = -1;
                    continue;
                }
                float width = 2.5f + Mathf.PerlinNoise(p.x*.07f+31,p.z*.07f+17)*7f;
                int start = vertices.Count;
                vertices.Add(p - outward * .15f + Vector3.up * .02f);
                var middle = p + outward * width;
                middle.y = Mathf.Max(waterHeight + .09f, p.y - .12f);
                vertices.Add(middle);
                var toe = middle + outward * 2.2f;
                toe.y = Mathf.Min(middle.y-.35f,waterHeight-.25f);
                vertices.Add(toe);
                for (int j=0; j<3; j++) uv.Add(new Vector2(vertices[start+j].x,vertices[start+j].z)*.4f);
                if (previous >= 0)
                {
                    for (int j=0; j<2; j++)
                    {
                        int x=previous+j, y=start+j;
                        if (Vector3.Cross(vertices[x+1]-vertices[x],vertices[y]-vertices[x]).y>0)
                            triangles.AddRange(new[]{x,x+1,y,y,x+1,y+1});
                        else triangles.AddRange(new[]{x,y,x+1,y,y+1,x+1});
                    }
                }
                previous = start;
            }
            if (triangles.Count==0) return;
            var mesh = new Mesh { name = "Barranco " + terrain.name };
            mesh.SetVertices(vertices); mesh.SetTriangles(triangles,0); mesh.SetUVs(0,uv);
            mesh.RecalculateNormals(); mesh.RecalculateBounds();
            AssetDatabase.CreateAsset(mesh,AssetDatabase.GenerateUniqueAssetPath(Art+mesh.name+".asset"));
            var part = new GameObject(mesh.name);
            part.transform.SetParent(group,false);
            part.AddComponent<MeshFilter>().sharedMesh=mesh;
            part.AddComponent<MeshRenderer>().sharedMaterial=material;
        }

        public static void FinishWorld()
        {
            var scene = EditorSceneManager.OpenScene(Destination);
            if (GameObject.Find("RC149 Margens e sub-bosque")) { Verify(); return; }
            var group=new GameObject("RC149 Margens e sub-bosque").transform;
            var water=GameObject.Find("Continuous horizon water").transform;
            foreach (string name in new[]{"Northern district terrain","Eastern forest terrain"})
            {
                var terrain=GameObject.Find(name).GetComponent<BoxCollider>();
                var box=terrain.bounds;
                var northWest=new Vector3(box.min.x,box.max.y,box.max.z);
                var southEast=new Vector3(box.max.x,box.max.y,box.min.z);
                var northEast=box.max;
                var mat=terrain.GetComponent<Renderer>().sharedMaterial;
                Bank(group,terrain,northWest,northEast,Vector3.forward,water.position.y,mat);
                Bank(group,terrain,southEast,northEast,Vector3.right,water.position.y,mat);
            }
            var forest=GameObject.Find("RC05 Natural forest").transform;
            var leaves=AssetDatabase.LoadAssetAtPath<Material>("Assets/Colares/Generated/RC1183/Garden leaves.mat");
            var fernMaterial=new Material(leaves){enableInstancing=true};
            AssetDatabase.CreateAsset(fernMaterial,Art+"Samambaia.mat");
            int ferns=0, roofs=0;
            foreach (Transform tree in forest)
            {
                if(!tree.gameObject.activeInHierarchy || !tree.name.StartsWith("Tree ")) continue;
                var p=tree.position+tree.right*1.3f;
                if (!Physics.Raycast(p+Vector3.up*3,Vector3.down,out var hit,6) || hit.normal.y<.78f) continue;
                string ground=hit.collider.name.ToLowerInvariant();
                if (!ground.Contains("terrain") && !ground.Contains("ground") && ground!="land") continue;
                if (Physics.CheckSphere(hit.point+Vector3.up*.6f,.47f)) continue;
                float height=.48f+Mathf.PerlinNoise(p.x,p.z)*.48f;
                InstallMesh(group,"Samambaia",fernMaterial,hit.point+Vector3.up*height*.5f,
                    new Vector3(height*2,height,height*2));
                ferns++;
            }
            foreach(Transform house in GameObject.Find("RC18 World Expansion").transform)
            {
                if(!house.name.StartsWith("Residencia norte ")) continue;
                foreach(Transform panel in house)
                {
                    if(panel.name!="Roof") continue;
                    var mat=panel.GetComponent<Renderer>().sharedMaterial;
                    string model=mat.name.Contains("Clay",StringComparison.OrdinalIgnoreCase)?"TelhasDeBarro":"ChapaOndulada";
                    InstallMesh(panel,model,mat,new Vector3(0,.69f,0),new Vector3(1,.38f,1));
                    roofs++;
                }
            }
            if(roofs!=16 || ferns==0) throw new InvalidDataException($"Telhados {roofs}, samambaias {ferns}");
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene)) throw new IOException(Destination);
            Debug.Log($"RC149 ambiente: {roofs} águas de telhado e {ferns} samambaias");
            Verify();
        }

        public static void BuildWindows()
        {
            Verify();
            const string output = "Builds/WorldNarrative/Colares1977.exe";
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new[] { Destination }, locationPathName = output,
                target = BuildTarget.StandaloneWindows64
            });
            if (report.summary.result != BuildResult.Succeeded || !File.Exists(output))
                throw new InvalidOperationException(report.summary.result.ToString());
            Debug.Log($"RC149 Windows x64: {report.summary.totalSize} bytes");
        }

        static void Capture(string path, string label)
        {
            EditorSceneManager.OpenScene(path);
            var house = GameObject.Find("Residencia norte 3").transform;
            var camera = new GameObject("Câmera de auditoria").AddComponent<Camera>();
            camera.transform.position = house.TransformPoint(new Vector3(-6.3f,3.2f,-11));
            camera.transform.LookAt(house.TransformPoint(new Vector3(0,1.9f,-1.5f)));
            camera.fieldOfView = 53;
            var target=RenderTexture.GetTemporary(960,540,24);
            var prev=RenderTexture.active;
            var pixels=new Texture2D(960,540,TextureFormat.RGB24,false);
            try
            {
                camera.targetTexture=target;
                camera.Render();
                RenderTexture.active=target;
                pixels.ReadPixels(new Rect(0,0,960,540),0,0);
                pixels.Apply();
                File.WriteAllBytes("QA/"+label+".png",pixels.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture=null;
                RenderTexture.active=prev;
                RenderTexture.ReleaseTemporary(target);
                Object.DestroyImmediate(pixels);
                Object.DestroyImmediate(camera.gameObject);
            }
        }

        public static void Inspect()
        {
            Verify();
            var paths = AssetDatabase.GetDependencies(Destination,true)
                .Where(p=>p.StartsWith("Assets/")).ToArray();
            File.WriteAllLines("QA/RC149-dependencies.txt",paths);
            Capture(Source,"RC1472-varanda");
            Capture(Destination,"RC149-varanda");
        }

        public static void Grade()
        {
            var scene=EditorSceneManager.OpenScene(Destination);
            Color[] paints={
                new Color(.82f,.73f,.56f),new Color(.49f,.66f,.55f),new Color(.69f,.76f,.72f),
                new Color(.49f,.60f,.67f),new Color(.79f,.59f,.43f),new Color(.57f,.54f,.46f)
            };
            foreach(Transform house in GameObject.Find("RC18 World Expansion").transform)
            {
                var porch=house.Find("RC1482 Porch");
                if(!porch) continue;
                int style=int.Parse(house.name.Substring("Residencia norte ".Length))%6;
                string name="Cobertura"+(style+1);
                if(!porch.Find(name))
                {
                    var oldRoof=porch.Find("Porch roof");
                    float height=new[]{.50f,.37f,.64f,.30f,.79f,.47f}[style];
                    var canopy=InstallMesh(porch,name,oldRoof.GetComponent<Renderer>().sharedMaterial,
                        oldRoof.localPosition+Vector3.up*(height*.5f-.07f),
                        new Vector3(oldRoof.localScale.x+.32f,height,oldRoof.localScale.z+.08f));
                    oldRoof.gameObject.SetActive(false);
                    // A single shallow rain shelter, clear of the doorway below.
                    var cover=new GameObject("Porch canopy collision").AddComponent<BoxCollider>();
                    cover.transform.SetParent(porch,false);
                    cover.transform.localPosition=oldRoof.localPosition;
                    cover.size=new Vector3(oldRoof.localScale.x,.08f,oldRoof.localScale.z);
                    canopy.gameObject.isStatic=true;
                }
                string path=Art+"Madeira"+(style+1)+".mat";
                var paint=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(!paint)
                {
                    paint=new Material(house.Find("Front").GetComponent<Renderer>().sharedMaterial);
                    paint.color=paints[style];
                    paint.enableInstancing=true;
                    paint.SetFloat("_Smoothness",.13f);
                    AssetDatabase.CreateAsset(paint,path);
                }
                foreach(Transform board in house)
                    if(board.name=="Front"||board.name=="Side"||board.name=="Back")
                        board.GetComponent<Renderer>().sharedMaterial=paint;
            }
            foreach(var door in Object.FindObjectsByType<HouseDoor91>(FindObjectsSortMode.None))
            {
                var frame=door.transform.parent;
                var left=frame.Find("Door jamb L");
                var right=frame.Find("Door jamb R");
                var panel=door.transform.Find("Door");
                if(!left || !right || !panel) continue;
                float innerLeft=left.localPosition.x+left.localScale.x*.5f;
                float innerRight=right.localPosition.x-right.localScale.x*.5f;
                float pivotX=innerLeft+panel.localScale.z*.5f+.018f;
                var pivot=door.transform.localPosition;
                pivot.x=pivotX;
                door.transform.localPosition=pivot;
                var scale=door.transform.localScale;
                scale.x=(innerRight-.016f-pivotX)/panel.localScale.x;
                door.transform.localScale=scale;
            }
            var palm=AssetDatabase.LoadAssetAtPath<GameObject>(Art+"CopaDePalmeira.obj")
                .GetComponentInChildren<MeshFilter>().sharedMesh;
            foreach(var filter in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
            {
                if(filter.name!="Palm fronds" || filter.transform.parent.name!="Palm crown")continue;
                filter.sharedMesh=palm;
                float size=3.4f/Mathf.Max(.001f,palm.bounds.size.x);
                filter.transform.localScale=Vector3.one*size;
            }
            var sky=AssetDatabase.LoadAssetAtPath<Material>(Art+"Ceu.mat");
            if(!sky)
            {
                sky=new Material(Shader.Find("Colares/Noite do estuario"));
                AssetDatabase.CreateAsset(sky,Art+"Ceu.mat");
            }
            RenderSettings.skybox=sky;
            RenderSettings.fog=true;
            RenderSettings.fogMode=FogMode.Linear;
            RenderSettings.fogColor=new Color(.10f,.16f,.18f);
            RenderSettings.fogStartDistance=34;
            RenderSettings.fogEndDistance=146;
            var player=Object.FindFirstObjectByType<FoundationPlayer>();
            player.GetComponentInChildren<Camera>(true).clearFlags=CameraClearFlags.Skybox;
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new IOException(Destination);
            Inspect();
        }

        public static void Smoke()
        {
            Verify();
            SessionState.SetBool("Colares.RC149.Smoke",true);
            EditorApplication.EnterPlaymode();
        }

        [InitializeOnLoadMethod]
        static void ResumeSmoke()
        {
            if (!Application.isBatchMode || !SessionState.GetBool("Colares.RC149.Smoke",false)) return;
            double started=EditorApplication.timeSinceStartup;
            int stage=0;
            EditorApplication.update += Tick;
            void Tick()
            {
                try
                {
                    if (EditorApplication.timeSinceStartup-started>90) throw new TimeoutException("Play Mode");
                    if (!EditorApplication.isPlaying || Time.frameCount<5) return;
                    var menu=Object.FindFirstObjectByType<Menu16>();
                    if(stage==0)
                    {
                        if(!menu || Time.timeScale!=0) throw new InvalidDataException("Menu inicial");
                        menu.SendMessage("Resume");
                        stage++;
                        return;
                    }
                    if(stage==1 && Time.frameCount>12)
                    {
                        var interaction=Object.FindFirstObjectByType<Interaction17>();
                        if(!interaction || !interaction.flashlight || !interaction.flashlight.enabled)
                            throw new InvalidDataException("Lanterna");
                        var dialogue=Object.FindFirstObjectByType<VillageDialogue10>();
                        var resident=Object.FindFirstObjectByType<VillageResident10>();
                        dialogue.SendMessage("Open",resident);
                        if(VillageDialogue10.Speaking!=resident) throw new InvalidDataException("Diálogo");
                        dialogue.SendMessage("Close");
                        if(VillageDialogue10.Speaking) throw new InvalidDataException("Fechar diálogo");
                        var probe=typeof(HouseDoor91).GetMethod("Obstructed",
                            System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
                        int tested=0;
                        var blocked=new List<string>();
                        foreach(var door in Object.FindObjectsByType<HouseDoor91>(FindObjectsSortMode.None))
                        {
                            for(int i=1;i<=30;i++)
                            {
                                if((bool)probe.Invoke(door,new object[]{i/30f}))
                                {
                                    var blocker=typeof(HouseDoor91).GetField("blocker",
                                        System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)
                                        .GetValue(door) as Collider;
                                    blocked.Add($"{door.transform.position} a {i*3} graus: {blocker}");
                                    break;
                                }
                            }
                            tested++;
                        }
                        if(blocked.Count>0)throw new InvalidDataException("Portas: "+string.Join(" | ",blocked));
                        var cine=Object.FindFirstObjectByType<Cinematic15>();
                        if(!cine.Playing)cine.SendMessage("Begin",(object)0);
                        if(!cine.Playing)throw new InvalidDataException("Introdução");
                        cine.SendMessage("Finish");
                        if(cine.Playing)throw new InvalidDataException("Saída da introdução");
                        for(int chapter=0;chapter<8;chapter++)
                        {
                            int evidence=chapter*2;
                            if(Narrative121.Chapter(Mathf.Min(8,evidence),Mathf.Max(0,evidence-8))!=chapter)
                                throw new InvalidDataException("Capítulo "+chapter);
                        }
                        Debug.Log("RC149: entrada e saída da introdução e oito limiares de capítulo aprovados.");
                        TestCheckpoint();
                        Reconstruction150.TestProgression();
                        Debug.Log($"RC149: {tested} arcos de porta testados em intervalos de 3 graus.");
                        Debug.Log("RC149 Play Mode: menu, retomada, lanterna ligada e abrir/fechar diálogo aprovados.");
                        End(0);
                    }
                }
                catch(Exception e){Debug.LogException(e);End(1);}
            }
            void End(int code)
            {
                EditorApplication.update-=Tick;
                SessionState.EraseBool("Colares.RC149.Smoke");
                EditorApplication.Exit(code);
            }
        }

        static void TestCheckpoint()
        {
            string prefix="Colares.QA."+Guid.NewGuid().ToString("N");
            var player=Object.FindFirstObjectByType<FoundationPlayer>();
            var motor=player.GetComponent<CharacterController>();
            try
            {
                if(!Physics.Raycast(new Vector3(0,4,140),Vector3.down,out var floor,8))
                    throw new InvalidDataException("Estrada norte sem piso");
                motor.enabled=false;
                player.transform.position=floor.point+Vector3.up*.05f;
                motor.enabled=true;
                motor.Move(Vector3.down*.18f);
                var expected=player.transform.position;
                player.SendMessage("WriteCheckpoint",prefix);
                if(!PlayerPrefs.HasKey(prefix+"Scene"))throw new InvalidDataException("Gravação do checkpoint");
                motor.Move(Vector3.forward*1.5f);
                if(Vector3.Distance(expected,player.transform.position)<.8f)throw new InvalidDataException("Deslocamento de teste");
                PlayerPrefs.SetString(prefix+"Scene","Colares_RC1472");
                player.SendMessage("ReadCheckpoint",prefix);
                if(Vector3.Distance(expected,player.transform.position)>.03f)
                    throw new InvalidDataException("Recuperação do checkpoint RC147.2");
                Debug.Log("RC149: checkpoint gravado e posição restaurada no distrito norte com chave isolada.");
            }
            finally
            {
                foreach(string key in new[]{"Scene","X","Y","Z","Yaw","Pitch","Torch"})PlayerPrefs.DeleteKey(prefix+key);
                PlayerPrefs.Save();
            }
        }
    }
}

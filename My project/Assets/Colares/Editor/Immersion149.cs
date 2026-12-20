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

        static void InstallMesh(Transform parent, string model, Material material,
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
            const string output = "Builds/RC1490/Colares1977.exe";
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = new[] { Destination }, locationPathName = output,
                target = BuildTarget.StandaloneWindows64
            });
            if (report.summary.result != BuildResult.Succeeded || !File.Exists(output))
                throw new InvalidOperationException(report.summary.result.ToString());
            Debug.Log($"RC149 Windows x64: {report.summary.totalSize} bytes");
        }
    }
}

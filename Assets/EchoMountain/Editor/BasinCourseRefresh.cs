using System;
using System.Collections.Generic;
using System.Linq;
using EchoMountain.Riding;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace EchoMountain.EditorTools
{
    // Explicit authoring command: never regenerates terrain during gameplay.
    public static class BasinCourseRefresh
    {
        private const string RootName = "Separated basin runs";
        public static float RidgeCentre(float z) => 22f * Mathf.Sin((z - 180f) * 0.018f);

        [MenuItem("Echo Mountain/Refresh three basin runs")]
        public static void Apply()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(FreeRoamMap.ScenePath);
            var map = Object.FindFirstObjectByType<FreeRoamMap>();
            if (map.transform.Find(RootName) is Transform existing)
            {
                FinishDetails(existing);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                AssetDatabase.SaveAssets();
                return;
            }
            var terrain = map.Terrain;
            var data = terrain.terrainData;
            Undo.RegisterCompleteObjectUndo(data, "Shape separated basin runs");
            var heights = data.GetHeights(0, 0, data.heightmapResolution, data.heightmapResolution);
            Vector3 origin = terrain.transform.position, size = data.size;
            for (int z = 0; z < data.heightmapResolution; z++)
            for (int x = 0; x < data.heightmapResolution; x++)
            {
                float wx = origin.x + size.x * x / (data.heightmapResolution - 1);
                float wz = origin.z + size.z * z / (data.heightmapResolution - 1);
                float h = heights[z, x] * size.y;
                if (wz >= 15f && wz <= 710f)
                {
                    // Large smooth in-run, uphill kicker, then a broad steep landing.
                    float lane = 1f - Smooth(22f, 45f, Mathf.Abs(wx + 160f));
                    float inrun = 232f - (wz - 25f) * 0.40f;
                    float ramp = 18f * Mathf.Pow(Mathf.Clamp01((wz - 125f) / 45f), 2f);
                    if (wz > 170f) ramp = 18f * (1f - Smooth(170f, 245f, wz));
                    float blend = Smooth(15f, 35f, wz) * (1f - Smooth(660f, 710f, wz));
                    h = Mathf.Lerp(h, inrun + ramp, lane * blend);
                    if (wz > 175f)
                    {
                        float offset = Mathf.Abs(wx - RidgeCentre(wz));
                        float west = 1f - Smooth(14f, 27f, offset);
                        float bed = 222f - 0.243f * (wz + 20f);
                        float bank = 2.8f * Smooth(9f, 15f, offset);
                        h = Mathf.Lerp(h, bed + bank, west * Smooth(175f, 195f, wz));
                    }
                    h += 14f * Mathf.Exp(-Mathf.Pow((wx + 80f) / 13f, 2f));
                    h += 12f * Mathf.Exp(-Mathf.Pow((wx - 70f) / 13f, 2f));
                }
                heights[z, x] = Mathf.Clamp01(h / size.y);
            }
            data.SetHeights(0, 0, heights);
            terrain.Flush();
            EditorUtility.SetDirty(data);
            var root = new GameObject(RootName).transform;
            Undo.RegisterCreatedObjectUndo(root.gameObject, "Author three basin runs");
            root.SetParent(map.transform, false);
            var snow = AssetDatabase.LoadAssetAtPath<Material>(SunsetBasinBuilder.Folder + "/Fir snow caps.mat");
            var steel = AssetDatabase.LoadAssetAtPath<Material>(SunsetBasinBuilder.Folder + "/Rail graphite.mat");
            var cap = AssetDatabase.LoadAssetAtPath<Material>(SunsetBasinBuilder.Folder + "/Rail riding surface.mat");
            var barriers = new GameObject("West Ridge molded safety barriers").transform;
            barriers.SetParent(root, false);
            for (float z = 182f; z < 695f; z += 3f)
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 a = Surface(RidgeCentre(z) + side * 14f, z, 0.65f);
                Vector3 b = Surface(RidgeCentre(z + 3f) + side * 14f, z + 3f, 0.65f);
                Block(barriers, "White plastic barrier", (a + b) * 0.5f,
                    new Vector3(0.85f, 1.45f, Vector3.Distance(a, b) + 0.16f), Quaternion.LookRotation(b - a), snow);
            }
            var starts = Enumerable.Range(0, map.DropInCount).Select(map.DropIn).ToArray();
            MoveStart(starts[0], -160f, 35f);
            MoveStart(starts[1], RidgeCentre(185f), 185f);
            // Existing easy features and their splines remain intact.
            var rails = new List<FreeRoamMap.Rail>(map.Rails);
            AddRail("Easy rounded rail", 146f, 336f, 146f, 348f, 0.55f, 0.44f, true);
            AddRail("Medium ledge", 143f, 430f, 143f, 448f, 0.85f, 0.85f, false);
            AddRail("Medium narrow rail", 148f, 510f, 143f, 531f, 1.0f, 0.24f, true);
            AddRail("Hard diagonal rail", 132f, 586f, 141f, 610f, 1.3f, 0.22f, true);
            AddRail("Hard transfer ledge", 146f, 630f, 138f, 657f, 1.5f, 0.45f, false);
            map.Configure(terrain, starts, rails.ToArray());
            // Replace old procedural groves so no legacy trunk blocks a redesigned line.
            var oldForest = map.transform.Find("Snow-covered fir groves");
            if (oldForest) { Undo.RecordObject(oldForest.gameObject, "Replace groves"); oldForest.gameObject.SetActive(false); }
            var markers = map.transform.Find("Approach markers");
            if (markers) { Undo.RecordObject(markers.gameObject, "Replace approach markers"); markers.gameObject.SetActive(false); }
            PlantPines(root, terrain);
            FinishDetails(root);
            var board = map.transform.Find("Diagnostic board");
            Undo.RecordObject(board, "Move board to big air start");
            board.SetPositionAndRotation(starts[0].position, starts[0].rotation);
            EditorUtility.SetDirty(map);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save refreshed basin.");
            AssetDatabase.SaveAssets();
            RailSplineAuthoring.Apply();

            Vector3 Surface(float x, float z, float up = 0f) => SunsetBasinBuilder.Surface(terrain, x, z, up);
            void MoveStart(Transform start, float x, float z)
            {
                Undo.RecordObject(start, "Position drop-in");
                start.SetPositionAndRotation(Surface(x, z, 0.17f),
                    Quaternion.LookRotation(Surface(x, z + 1f) - Surface(x, z)));
            }
            void AddRail(string name, float x, float z, float ex, float ez, float clearance, float width, bool round)
            {
                var a = Surface(x, z, clearance); var b = Surface(ex, ez, clearance);
                float raise = 0f;
                for (int i = 0; i <= 32; i++)
                {
                    var p = Vector3.Lerp(a, b, i / 32f);
                    raise = Mathf.Max(raise, Surface(p.x, p.z, clearance).y - p.y);
                }
                a.y += raise; b.y += raise;
                var group = new GameObject(name).transform; group.SetParent(root, false);
                var rotation = Quaternion.LookRotation(b - a);
                var top = Block(group, "Grind surface", (a + b) * 0.5f - rotation * Vector3.up * 0.04f,
                    new Vector3(width, 0.08f, Vector3.Distance(a, b)), rotation, cap);
                if (round)
                {
                    top.GetComponent<MeshRenderer>().enabled = false;
                    var tube = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    tube.name = "Rounded rail cap"; tube.transform.SetParent(group, false);
                    tube.transform.SetPositionAndRotation((a + b) * 0.5f - rotation * Vector3.up * width * 0.5f,
                        rotation * Quaternion.Euler(90f, 0f, 0f));
                    tube.transform.localScale = new Vector3(width, Vector3.Distance(a, b) * 0.5f, width);
                    tube.GetComponent<Renderer>().sharedMaterial = cap;
                    Object.DestroyImmediate(tube.GetComponent<Collider>());
                }
                for (int i = 0; i <= 3; i++)
                {
                    var p = Vector3.Lerp(a, b, i / 3f); float bottom = Surface(p.x, p.z).y;
                    Block(group, "Steel support", new Vector3(p.x, (bottom + p.y) * 0.5f, p.z),
                        new Vector3(0.13f, p.y - bottom, 0.13f), Quaternion.identity, steel);
                }
                rails.Add(new FreeRoamMap.Rail { start = a, end = b, surface = top.GetComponent<BoxCollider>() });
            }
        }

        private static void FinishDetails(Transform root)
        {
            var map = root.GetComponentInParent<FreeRoamMap>();
            var terrain = map.Terrain;
            {
                var data = terrain.terrainData;
                Undo.RegisterCompleteObjectUndo(data, "Smooth big air landing runout");
                int count = data.heightmapResolution;
                var heights = data.GetHeights(0, 0, count, count);
                for (int z = 0; z < count; z++)
                {
                    float wz = terrain.transform.position.z + data.size.z * z / (count - 1);
                    if (wz <= 245f || wz >= 710f) continue;
                    for (int x = 0; x < count; x++)
                    {
                        float wx = terrain.transform.position.x + data.size.x * x / (count - 1);
                        float lane = 1f - Smooth(22f, 45f, Mathf.Abs(wx + 160f));
                        if (lane <= 0f) continue;
                        float after = 144f - (wz - 245f) * 0.243f;
                        float blend = 1f - Smooth(660f, 710f, wz);
                        float height = Mathf.Lerp(SunsetBasinLandforms.Height(wx, wz), after, lane * blend);
                        height += 14f * Mathf.Exp(-Mathf.Pow((wx + 80f) / 13f, 2f));
                        height += 12f * Mathf.Exp(-Mathf.Pow((wx - 70f) / 13f, 2f));
                        heights[z, x] = Mathf.Clamp01(height / data.size.y);
                    }
                }
                data.SetHeights(0, 0, heights); terrain.Flush(); EditorUtility.SetDirty(data);

            }
            var pine = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ThirdParty/Quaternius/Nature/PineTree_Snow_1.fbx");
            var random = new System.Random(204);
            foreach (Transform model in root.Find("Quaternius run boundary forest"))
            {
                if (model.name == "Trunk collision") continue;
                Undo.RecordObject(model, "Fit upright imported pine");
                model.rotation = Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f) * pine.transform.localRotation;
                var renderers = model.GetComponentsInChildren<Renderer>();
                Bounds bounds = renderers[0].bounds;
                foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
                model.localScale *= (11f + (float)random.NextDouble() * 6f) / bounds.size.y;
                bounds = renderers[0].bounds;
                foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
                model.position += Vector3.up * (SunsetBasinBuilder.Surface(terrain, model.position.x, model.position.z).y - bounds.min.y);
                PrefabUtility.RecordPrefabInstancePropertyModifications(model);
            }
            var west = map.DropIn(1);
            Undo.RecordObject(west, "Start West Ridge beyond the transition");
            Vector3 start = SunsetBasinBuilder.Surface(terrain, RidgeCentre(210f), 210f, 0.17f);
            Vector3 ahead = SunsetBasinBuilder.Surface(terrain, RidgeCentre(211f), 211f, 0.17f);
            west.SetPositionAndRotation(start, Quaternion.LookRotation(ahead - start));
            var palette = new Dictionary<string, string>
            { ["Wood"] = "Fir bark", ["Green"] = "Fir boughs", ["Snow"] = "Fir snow caps" };
            foreach (var renderer in root.Find("Quaternius run boundary forest").GetComponentsInChildren<MeshRenderer>())
            {
                Undo.RecordObject(renderer, "Use shared URP pine materials");
                renderer.sharedMaterials = renderer.sharedMaterials.Select(material =>
                    palette.TryGetValue(material.name, out string asset)
                        ? AssetDatabase.LoadAssetAtPath<Material>(SunsetBasinBuilder.Folder + "/" + asset + ".mat")
                        : material).ToArray();
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            }
            foreach (string name in new[] { "Medium ledge", "Hard transfer ledge" })
            {
                var group = root.Find(name);
                if (!group || group.Find("Ledge body")) continue;
                var top = group.Find("Grind surface");
                Block(group, "Ledge body", top.position - top.up * 0.30f,
                    new Vector3(top.localScale.x - 0.02f, 0.52f, top.localScale.z), top.rotation,
                    AssetDatabase.LoadAssetAtPath<Material>(SunsetBasinBuilder.Folder + "/Beacon ochre.mat"));
            }
        }

        private static float Smooth(float a, float b, float value) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, value));

        private static GameObject Block(Transform parent, string name, Vector3 position, Vector3 scale, Quaternion rotation, Material material)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name; go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(position, rotation); go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            go.isStatic = true;
            return go;
        }

        private static void PlantPines(Transform root, Terrain terrain)
        {
            var pine = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ThirdParty/Quaternius/Nature/PineTree_Snow_1.fbx");
            if (!pine) throw new InvalidOperationException("Imported CC0 snowy pine is missing.");
            var forest = new GameObject("Quaternius run boundary forest").transform;
            forest.SetParent(root, false);
            var random = new System.Random(1204);
            foreach (float boundary in new[] { -245f, -85f, 73f, 220f })
            for (float z = 24f; z < 760f; z += 13f)
            for (int row = 0; row < 2; row++)
            {
                float x = boundary + row * 8f + (float)random.NextDouble() * 4f;
                var point = SunsetBasinBuilder.Surface(terrain, x, z + row * 5f);
                var go = (GameObject)PrefabUtility.InstantiatePrefab(pine, forest);
                go.transform.position = point;
                go.transform.rotation = Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f) * go.transform.localRotation;
                var renderers = go.GetComponentsInChildren<Renderer>();
                Bounds bounds = renderers[0].bounds;
                foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
                float height = 11f + (float)random.NextDouble() * 6f;
                go.transform.localScale *= height / bounds.size.y;
                bounds = renderers[0].bounds;
                foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
                go.transform.position += Vector3.up * (point.y - bounds.min.y);
                var trunk = new GameObject("Trunk collision"); trunk.transform.SetParent(forest, false);
                trunk.transform.position = point;
                var collider = trunk.AddComponent<CapsuleCollider>();
                collider.center = Vector3.up * height * 0.18f; collider.height = height * 0.36f; collider.radius = 0.38f;
                go.isStatic = true;
                PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
            }
        }
    }
}

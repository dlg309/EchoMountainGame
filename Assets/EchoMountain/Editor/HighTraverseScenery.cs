using System;
using System.Linq;
using EchoMountain.Riding;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace EchoMountain.EditorTools
{
    public static class HighTraverseScenery
    {
        private const string Models = "Assets/ThirdParty/Quaternius/Nature/";
        private const string ClusterName = "High Traverse snowy pine and rocks";

        [MenuItem("Echo Mountain/Apply High Traverse scenery")]
        public static void Apply()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.GetSceneByPath(FreeRoamMap.ScenePath);
            if (!scene.isLoaded) scene = EditorSceneManager.OpenScene(FreeRoamMap.ScenePath);
            var map = scene.GetRootGameObjects().Select(root => root.GetComponent<FreeRoamMap>()).First(root => root);
            var forest = map.transform.Find("Snow-covered fir groves");
            if (forest.Find(ClusterName)) return;

            var pine = Load<GameObject>(Models + "PineTree_Snow_1.fbx");
            var rock = Load<GameObject>(Models + "Rock_Snow_1.fbx");
            var grove = forest.Find("Fir grove 1").GetComponent<MeshFilter>();
            var trunks = Enumerable.Range(0, grove.transform.GetSiblingIndex())
                .Select(index => forest.GetChild(index).GetComponent<CapsuleCollider>()).ToArray();
            var trunk = trunks.OrderBy(collider => Mathf.Abs(collider.transform.position.x)).First();
            Mesh original = grove.sharedMesh;
            // The grove builder appends the same number of unshared triangle vertices for each trunk.
            if (original.name != "Fir grove 1" || original.vertexCount != trunks.Length * SunsetBasinScenery.FirVertexCount)
                throw new InvalidOperationException("The authored layout of Fir grove 1 has changed.");

            var materials = new System.Collections.Generic.Dictionary<string, Material>
            {
                ["Wood"] = Load<Material>(SunsetBasinBuilder.Folder + "/Fir bark.mat"),
                ["Green"] = Load<Material>(SunsetBasinBuilder.Folder + "/Fir boughs.mat"),
                ["Snow"] = Load<Material>(SunsetBasinBuilder.Folder + "/Fir snow caps.mat"),
                ["Rock"] = Load<Material>(SunsetBasinBuilder.Folder + "/Peak plum rock.mat")
            };

            var cluster = new GameObject(ClusterName);
            Undo.RegisterCreatedObjectUndo(cluster, "Apply High Traverse scenery");
            Undo.SetTransformParent(cluster.transform, forest, "Parent High Traverse scenery");
            Vector3 basePoint = trunk.transform.position;
            Place(pine, cluster.transform, basePoint, 24f, trunk.height / 0.34f, materials);

            // Keep the decorative rocks on the outer side of the existing collision.
            PlaceRock(basePoint + new Vector3(-2.3f, 0f, 1.1f), 19f, 0.85f);
            PlaceRock(basePoint + new Vector3(-3.2f, 0f, 0.4f), 128f, 0.53f);
            PlaceRock(basePoint + new Vector3(-2.8f, 0f, 1.8f), 61f, 0.36f);

            Mesh remaining = Object.Instantiate(original);
            remaining.name = "Fir grove 1 with High Traverse pine";
            int begin = Array.IndexOf(trunks, trunk) * SunsetBasinScenery.FirVertexCount;
            int end = begin + SunsetBasinScenery.FirVertexCount;
            for (int section = 0; section < original.subMeshCount; section++)
                remaining.SetTriangles(original.GetTriangles(section).Where(index => index < begin || index >= end).ToArray(), section);
            Undo.RecordObject(grove, "Swap High Traverse pine");
            grove.sharedMesh = SunsetBasinBuilder.Save(remaining, "Fir grove 1 with High Traverse pine.asset");
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
                throw new InvalidOperationException("Could not save the High Traverse scenery.");

            void PlaceRock(Vector3 position, float yaw, float height) =>
                Place(rock, cluster.transform, SunsetBasinBuilder.Surface(map.Terrain, position.x, position.z, -0.08f),
                    yaw, height, materials);
        }

        private static void Place(GameObject source, Transform parent, Vector3 point, float yaw, float height,
            System.Collections.Generic.IReadOnlyDictionary<string, Material> materials)
        {
            var model = (GameObject)PrefabUtility.InstantiatePrefab(source, parent);
            Quaternion orientation = Quaternion.Euler(0f, yaw, 0f) * model.transform.localRotation;
            model.transform.SetPositionAndRotation(point, orientation);
            var renderers = model.GetComponentsInChildren<MeshRenderer>();
            Bounds bounds = renderers[0].bounds;
            foreach (var renderer in renderers)
            {
                bounds.Encapsulate(renderer.bounds);
                renderer.sharedMaterials = renderer.sharedMaterials.Select(material => materials[material.name]).ToArray();
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            }
            if (source.name.StartsWith("PineTree", StringComparison.Ordinal) &&
                bounds.size.y < Mathf.Max(bounds.size.x, bounds.size.z))
                throw new InvalidOperationException("The imported pine is not upright.");
            float scale = height / bounds.size.y;
            model.transform.localScale *= scale;
            model.transform.position += Vector3.up * ((point.y - bounds.min.y) * scale);
            PrefabUtility.RecordPrefabInstancePropertyModifications(model.transform);
        }

        private static T Load<T>(string path) where T : Object =>
            AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new InvalidOperationException($"Missing scenery asset {path}");
    }
}

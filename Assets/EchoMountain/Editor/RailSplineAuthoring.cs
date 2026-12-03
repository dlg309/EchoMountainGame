using System;
using System.Linq;
using EchoMountain.Riding;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Splines;

namespace EchoMountain.EditorTools
{
    public static class RailSplineAuthoring
    {
        [MenuItem("Echo Mountain/Add centre splines to Sunset Basin rails")]
        public static void Apply()
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.GetSceneByPath(FreeRoamMap.ScenePath);
            if (!scene.isLoaded) scene = EditorSceneManager.OpenScene(FreeRoamMap.ScenePath);
            var map = scene.GetRootGameObjects().Select(root => root.GetComponent<FreeRoamMap>()).First(value => value);
            var rails = map.Rails.ToArray();
            for (int i = 0; i < rails.Length; i++)
            {
                var rail = rails[i];
                if (rail.path) continue;
                var go = new GameObject("Grind centre spline");
                Undo.RegisterCreatedObjectUndo(go, "Create rail centre spline");
                go.transform.SetParent(rail.surface.transform.parent, false);
                go.transform.SetPositionAndRotation(rail.start, rail.surface.transform.rotation);
                var container = go.AddComponent<SplineContainer>();
                Vector3 end = go.transform.InverseTransformPoint(rail.end);
                container.Spline = new Spline(new[]
                {
                    new BezierKnot(Vector3.zero, -end / 3f, end / 3f),
                    new BezierKnot(end, -end / 3f, end / 3f)
                });
                rails[i].path = container;
            }
            Undo.RecordObject(map, "Assign rail centre splines");
            var starts = Enumerable.Range(0, map.DropInCount).Select(map.DropIn).ToArray();
            map.Configure(map.Terrain, starts, rails);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Could not save rail splines.");
        }
    }
}

using System;
using System.IO;
using EchoMountain.Riding;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEngine;

namespace EchoMountain.EditorTools
{
    public static class RiderPresentationAssets
    {
        [MenuItem("Echo Mountain/Prepare character presentation assets")]
        public static void Create()
        {
            const string folder = "Assets/EchoMountain/Resources/Characters";
            Directory.CreateDirectory(folder);
            AssetDatabase.Refresh();
            string[] models = RiderCustomization.CharacterModels;
            Directory.CreateDirectory(folder + "/Portraits");
            for (int index = 0; index < models.Length; index++)
            {
                string source = "Assets/ThirdParty/Quaternius/Rider/" + models[index] + ".fbx";
                var model = AssetDatabase.LoadAssetAtPath<GameObject>(source);
                if (!model) throw new InvalidOperationException("Missing model " + source);
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(model);
                try
                {
                    foreach (var animator in instance.GetComponentsInChildren<Animator>())
                        UnityEngine.Object.DestroyImmediate(animator);
                    PrefabUtility.SaveAsPrefabAsset(instance, folder + "/" + index + ".prefab");
                    Portrait(instance, folder + "/Portraits/" + index + ".png");
                }
                finally { UnityEngine.Object.DestroyImmediate(instance); }
            }
            const string path = "Assets/EchoMountain/Resources/RiderToon.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!material)
            {
                var shader = Shader.Find("Toon/Toon");
                if (!shader) throw new InvalidOperationException("Unity Toon Shader is unavailable.");
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetFloat("_Outline_Width", 0.12f);
            material.SetColor("_Outline_Color", new Color(0.035f, 0.055f, 0.07f));
            material.SetFloat("_Is_LightColor_Outline", 0f);
            material.SetFloat("_BaseColor_Step", 0.5f);
            material.SetFloat("_BaseShade_Feather", 0.08f);
            material.SetFloat("_ShadeColor_Step", 0.15f);
            material.SetFloat("_1st2nd_Shades_Feather", 0.08f);
            material.EnableKeyword("_OUTLINE_NML");
            material.EnableKeyword("_IS_CLIPPING_OFF");
            material.EnableKeyword("_IS_OUTLINE_CLIPPING_NO");
            EditorUtility.SetDirty(material);
            AssetDatabase.Refresh();
            AssetDatabase.SaveAssets();
        }
        private static void Portrait(GameObject model, string path)
        {
            var owned = new System.Collections.Generic.List<Material>();
            var cameraObject = new GameObject("Portrait camera");
            var lightObject = new GameObject("Portrait key");
            var fillObject = new GameObject("Portrait fill");
            var target = new RenderTexture(256, 320, 24);
            var texture = new Texture2D(256, 320, TextureFormat.RGB24, false);
            var previous = RenderTexture.active;
            try
            {
                foreach (var part in model.GetComponentsInChildren<Transform>()) part.gameObject.layer = 31;
                var skin = model.GetComponentInChildren<SkinnedMeshRenderer>();
                model.transform.localScale *= 1.65f / skin.bounds.size.y;
                model.transform.position = new Vector3(10000f, 10000f, 10000f);
                foreach (var renderer in model.GetComponentsInChildren<Renderer>())
                {
                    var palette = renderer.sharedMaterials;
                    for (int i = 0; i < palette.Length; i++)
                    {
                        palette[i] = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = palette[i].color };
                        owned.Add(palette[i]);
                    }
                    renderer.sharedMaterials = palette;
                }
                Bounds bounds = skin.bounds;
                var camera = cameraObject.AddComponent<Camera>();
                camera.cullingMask = 1 << 31;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.08f, 0.13f, 0.18f);
                camera.orthographic = true;
                camera.orthographicSize = 1.02f;
                camera.nearClipPlane = 0.05f;
                camera.farClipPlane = 20f;
                camera.transform.position = bounds.center + new Vector3(2.3f, 0.6f, 4f);
                camera.transform.LookAt(bounds.center);
                var key = lightObject.AddComponent<Light>();
                key.type = LightType.Directional; key.intensity = 1.6f; key.cullingMask = 1 << 31;
                key.transform.rotation = Quaternion.Euler(35f, -145f, 0f);
                var fill = fillObject.AddComponent<Light>();
                fill.type = LightType.Directional; fill.intensity = 0.7f; fill.cullingMask = 1 << 31;
                fill.transform.rotation = Quaternion.Euler(20f, 30f, 0f);
                target.Create();
                RenderPipeline.SubmitRenderRequest(camera, new RenderPipeline.StandardRequest { destination = target });
                RenderTexture.active = target;
                texture.ReadPixels(new Rect(0, 0, 256, 320), 0, 0); texture.Apply();
                File.WriteAllBytes(path, texture.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active = previous;
                UnityEngine.Object.DestroyImmediate(cameraObject);
                UnityEngine.Object.DestroyImmediate(lightObject);
                UnityEngine.Object.DestroyImmediate(fillObject);
                target.Release(); UnityEngine.Object.DestroyImmediate(target);
                UnityEngine.Object.DestroyImmediate(texture);
                foreach (var material in owned) UnityEngine.Object.DestroyImmediate(material);
            }
        }
    }
}

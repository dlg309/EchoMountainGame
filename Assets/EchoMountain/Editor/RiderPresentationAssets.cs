using System;
using System.IO;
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
            string[] models = { "Casual_Male", "Casual_Female" };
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
                    PrefabUtility.SaveAsPrefabAsset(instance, folder + "/" + (index + 1) + ".prefab");
                    foreach (var bone in instance.GetComponentsInChildren<Transform>())
                        if (bone.name == "Hips" || bone.name == "Foot.L" || bone.name == "Head")
                            Debug.Log($"CHARACTER_IMPORT {models[index]} {bone.name} {bone.position:F3}");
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
            AssetDatabase.SaveAssets();
        }
    }
}

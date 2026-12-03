using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace EchoMountain.Riding
{
    // Pose the imported skin from the same joint targets as the original board-mounted rider.
    internal sealed class CharacterModel : IDisposable
    {
        private readonly GameObject instance;
        private readonly Transform root;
        private readonly Dictionary<string, Transform> bones = new();
        private readonly Dictionary<string, Quaternion> restRotations = new();
        private readonly Dictionary<string, Vector3> restAxes = new();
        private readonly Dictionary<string, Vector3> localAxes = new();
        private readonly Dictionary<string, float> restLengths = new();
        private readonly Dictionary<string, Vector3> restScales = new();
        private readonly List<Material> materials = new();
        private readonly Dictionary<Material, string> slots = new();

        internal CharacterModel(GameObject prefab, Transform parent)
        {
            instance = Object.Instantiate(prefab, parent);
            instance.name = "Selected character";
            root = instance.transform;
            root.localRotation = Quaternion.Euler(0f, 90f, 0f) * root.localRotation;
            foreach (var animator in instance.GetComponentsInChildren<Animator>()) animator.enabled = false;
            foreach (var bone in instance.GetComponentsInChildren<Transform>()) bones.TryAdd(bone.name, bone);
            var skin = instance.GetComponentInChildren<SkinnedMeshRenderer>();
            float height = skin.bounds.size.y;
            root.localScale *= 1.65f / height;
            bones["Head"].localScale *= 0.60f;
            foreach (var renderer in instance.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                renderer.updateWhenOffscreen = true;
                var palette = renderer.sharedMaterials;
                for (int i = 0; i < palette.Length; i++)
                {
                    string slot = palette[i].name;
                    palette[i] = new Material(Shader.Find("Universal Render Pipeline/Lit"))
                    {
                        name = slot,
                        color = palette[i].color
                    };
                    materials.Add(palette[i]);
                    slots.Add(palette[i], slot);
                }
                renderer.sharedMaterials = palette;
            }
            Remember("Body", "Abdomen");
            Remember("Hips", "Abdomen");
            Remember("Abdomen", "Torso");
            Remember("Torso", "Neck");
            Remember("Neck", "Head");
            Remember("Head", "Head_end");
            foreach (string side in new[] { ".L", ".R" })
            {
                Remember("UpperLeg" + side, "LowerLeg" + side);
                Remember("LowerLeg" + side, "Foot" + side);
                Remember("Foot" + side, "Foot" + side + "_end");
                Remember("Shoulder" + side, "UpperArm" + side);
                Remember("UpperArm" + side, "LowerArm" + side);
                Remember("LowerArm" + side, "Fist" + side);
                Remember("Fist" + side, "Fist" + side + "_end");
            }
            // Independent pose bones let each segment keep its own width while matching joint distances.
            // The skin still uses the imported bind poses and the same bone transforms.
            foreach (Transform bone in skin.bones) bone.SetParent(root, true);
            foreach (var pair in restAxes) restScales[pair.Key] = bones[pair.Key].localScale;
        }

        private void Remember(string name, string child)
        {
            Transform bone = bones[name];
            restRotations[name] = Quaternion.Inverse(root.parent.rotation) * bone.rotation;
            restAxes[name] = root.parent.InverseTransformDirection(bones[child].position - bone.position).normalized;
            localAxes[name] = bone.InverseTransformDirection(bones[child].position - bone.position).normalized;
            restLengths[name] = root.parent.InverseTransformVector(bones[child].position - bone.position).magnitude;
        }

        private void Joint(string name, Vector3 point, Vector3 end)
        {
            Quaternion rotation = root.parent.rotation * Quaternion.FromToRotation(restAxes[name], (end - point).normalized)
                * restRotations[name];
            bones[name].SetPositionAndRotation(root.parent.TransformPoint(point), rotation);
            if (name != "Head")
            {
                Vector3 axis = localAxes[name];
                float ratio = (end - point).magnitude / Mathf.Max(0.001f, restLengths[name]);
                Vector3 scale = Vector3.one + (ratio - 1f) * new Vector3(axis.x * axis.x, axis.y * axis.y, axis.z * axis.z);
                bones[name].localScale = Vector3.Scale(restScales[name], scale);
            }
        }

        internal void Torso(Vector3 hips, Vector3 shoulder, Vector3 head)
        {
            Vector3 abdomen = Vector3.Lerp(hips, shoulder, 0.36f);
            Vector3 chest = Vector3.Lerp(hips, shoulder, 0.72f);
            Vector3 neck = shoulder + Vector3.up * 0.05f;
            Joint("Body", hips + Vector3.up * 0.035f, abdomen);
            Joint("Hips", hips, abdomen);
            Joint("Abdomen", abdomen, chest);
            Joint("Torso", chest, neck);
            Joint("Neck", neck, head - Vector3.up * 0.10f);
            Joint("Head", head - Vector3.up * 0.10f, head + Vector3.up * 0.12f);
        }

        internal void Limbs(int index, Vector3 hip, Vector3 knee, Vector3 ankle,
            Vector3 shoulder, Vector3 elbow, Vector3 hand)
        {
            string side = index == 0 ? ".R" : ".L";
            Joint("UpperLeg" + side, hip, knee);
            Joint("LowerLeg" + side, knee, ankle);
            Joint("Foot" + side, ankle - Vector3.up * 0.04f, ankle + Vector3.right * 0.18f);
            float lateral = index == 0 ? -1f : 1f;
            Joint("Shoulder" + side, shoulder - Vector3.forward * (lateral * 0.10f), shoulder);
            Joint("UpperArm" + side, shoulder, elbow);
            Vector3 handDirection = (hand - elbow).normalized;
            Vector3 wrist = hand - handDirection * 0.06f;
            Joint("LowerArm" + side, elbow, wrist);
            Joint("Fist" + side, wrist, hand + handDirection * 0.02f);
        }

        internal void Apply(RiderLook look)
        {
            foreach (Material material in materials)
            {
                string slot = slots[material];
                Color color = slot == "Shirt" ? RiderCustomization.Colors[look.jacket]
                    : slot == "Pants" ? RiderCustomization.Colors[look.pants]
                    : slot == "Skin" || slot == "Face" ? new Color(0.66f, 0.44f, 0.31f)
                    : new Color(0.09f, 0.07f, 0.06f);
                RiderShading.Apply(material, color, look.toon);
            }
        }

        public void Dispose()
        {
            instance.SetActive(false);
            Object.Destroy(instance);
            foreach (Material material in materials) Object.Destroy(material);
        }
    }
}

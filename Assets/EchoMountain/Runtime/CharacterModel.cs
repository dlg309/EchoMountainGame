using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace EchoMountain.Riding
{
    // Uniform model scale and fixed-length IK preserve the pack artist's proportions.
    internal sealed class CharacterModel : IDisposable
    {
        private readonly GameObject instance;
        private readonly Transform root, space;
        private readonly Dictionary<string, Transform> bones = new();
        private readonly Dictionary<string, Quaternion> restRotation = new();
        private readonly Dictionary<string, Vector3> restPosition = new();
        private readonly Dictionary<Material, Color> materials = new();
        private readonly float footSpread;
        private const float AnkleHeight = 0.16f;
        private Quaternion torsoRotation;
        private Vector3 pelvis;

        internal CharacterModel(GameObject prefab, Transform parent, float footSpread)
        {
            instance = Object.Instantiate(prefab, parent);
            instance.name = "Selected character";
            root = instance.transform;
            space = parent;
            this.footSpread = footSpread;
            root.localRotation = Quaternion.Euler(0f, 90f, 0f) * root.localRotation;
            foreach (var animator in instance.GetComponentsInChildren<Animator>()) animator.enabled = false;
            var skin = instance.GetComponentInChildren<SkinnedMeshRenderer>();
            // Use the visible bind pose in board space. Cached skin bounds can depend on
            // animation bounds and the current board tilt.
            var mesh = new Mesh();
            // Compensate the FBX renderer scale before localToWorld applies it.
            // Without this, the imported 100x scale is counted twice.
            skin.BakeMesh(mesh, true);
            float bottom = float.PositiveInfinity, top = float.NegativeInfinity;
            Matrix4x4 meshToBoard = space.worldToLocalMatrix * skin.transform.localToWorldMatrix;
            foreach (Vector3 vertex in mesh.vertices)
            {
                float y = meshToBoard.MultiplyPoint3x4(vertex).y;
                bottom = Mathf.Min(bottom, y);
                top = Mathf.Max(top, y);
            }
            Object.Destroy(mesh);
            float height = top - bottom;
            if (height > 0.001f && !float.IsInfinity(height)) root.localScale *= 1.65f / height;
            foreach (var bone in instance.GetComponentsInChildren<Transform>())
            {
                bones.TryAdd(bone.name, bone);
                restPosition.TryAdd(bone.name, space.InverseTransformPoint(bone.position));
                restRotation.TryAdd(bone.name, Quaternion.Inverse(space.rotation) * bone.rotation);
            }
            foreach (var renderer in instance.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                renderer.updateWhenOffscreen = true;
                var palette = renderer.sharedMaterials;
                for (int i = 0; i < palette.Length; i++)
                {
                    Color color = palette[i].color;
                    palette[i] = new Material(Shader.Find("Universal Render Pipeline/Lit"))
                        { name = palette[i].name, color = color };
                    materials.Add(palette[i], color);
                }
                renderer.sharedMaterials = palette;
            }
            // Independent bones retain imported bind poses and their original scale.
            foreach (Transform bone in skin.bones) bone.SetParent(root, true);
        }

        private float Length(string from, string to) => Vector3.Distance(restPosition[from], restPosition[to]);
        private Vector3 TorsoPoint(string name) => pelvis + torsoRotation * (restPosition[name] - restPosition["Hips"]);
        private void Joint(string name, string child, Vector3 point, Vector3 end)
        {
            Quaternion rotation = Quaternion.FromToRotation(restPosition[child] - restPosition[name], end - point)
                * restRotation[name];
            bones[name].SetPositionAndRotation(space.TransformPoint(point), space.rotation * rotation);
        }
        internal void Torso(Vector3 hips, Vector3 shoulder)
        {
            float legLength = Length("UpperLeg.L", "LowerLeg.L") + Length("LowerLeg.L", "Foot.L");
            pelvis = hips;
            pelvis.y = AnkleHeight + legLength * Mathf.Lerp(0.52f, 0.80f, Mathf.InverseLerp(0.58f, 0.91f, hips.y));
            torsoRotation = Quaternion.FromToRotation(Vector3.up, shoulder - hips);
            // Lower the pelvis before posing if either planted foot would overextend its leg.
            LimitPelvisHeight(".R", -footSpread);
            LimitPelvisHeight(".L", footSpread);
            foreach (string name in new[] { "Body", "Hips", "Abdomen", "Torso", "Neck", "Head" })
                bones[name].SetPositionAndRotation(space.TransformPoint(TorsoPoint(name)),
                    space.rotation * torsoRotation * restRotation[name]);
        }

        private void LimitPelvisHeight(string side, float bindingZ)
        {
            string upper = "UpperLeg" + side, lower = "LowerLeg" + side, foot = "Foot" + side;
            Vector3 hip = TorsoPoint(upper);
            float reach = Length(upper, lower) + Length(lower, foot) - 0.002f;
            float lateral = hip.z - bindingZ;
            float rise = Mathf.Sqrt(Mathf.Max(0f, reach * reach - hip.x * hip.x - lateral * lateral));
            pelvis.y = Mathf.Min(pelvis.y, AnkleHeight + rise - (hip.y - pelvis.y));
        }

        private static Vector3 Bend(Vector3 start, Vector3 end, float upper, float lower, Vector3 pole)
        {
            Vector3 delta = end - start;
            float distance = Mathf.Clamp(delta.magnitude, Mathf.Abs(upper - lower) + 0.001f, upper + lower - 0.001f);
            Vector3 direction = delta.normalized;
            float along = (upper * upper - lower * lower + distance * distance) / (2f * distance);
            Vector3 perpendicular = Vector3.ProjectOnPlane(pole, direction).normalized;
            return start + direction * along + perpendicular * Mathf.Sqrt(Mathf.Max(0f, upper * upper - along * along));
        }
        internal void Limbs(int index, Vector3 ankle, Vector3 elbow, Vector3 hand)
        {
            string side = index == 0 ? ".R" : ".L";
            string upperLeg = "UpperLeg" + side, lowerLeg = "LowerLeg" + side, foot = "Foot" + side;
            Vector3 hip = TorsoPoint(upperLeg);
            ankle.y = AnkleHeight;
            float thigh = Length(upperLeg, lowerLeg), shin = Length(lowerLeg, foot);
            ankle = Reach(hip, ankle, thigh, shin);
            Vector3 knee = Bend(hip, ankle, thigh, shin, Vector3.right);
            Joint(upperLeg, lowerLeg, hip, knee);
            Joint(lowerLeg, foot, knee, ankle);
            bones[foot].SetPositionAndRotation(space.TransformPoint(ankle), space.rotation * restRotation[foot]);

            string clavicle = "Shoulder" + side, upperArm = "UpperArm" + side,
                lowerArm = "LowerArm" + side, fist = "Fist" + side;
            Vector3 collar = TorsoPoint(clavicle);
            Vector3 shoulder = TorsoPoint(upperArm);
            Joint(clavicle, upperArm, collar, shoulder);
            float upper = Length(upperArm, lowerArm), lower = Length(lowerArm, fist);
            // Relax the arms relative to the fitted shoulder, rather than reaching
            // upward toward the diagnostic rig's taller shoulder targets.
            if (hand.y > 0.45f)
            {
                float sideSign = index == 0 ? -1f : 1f;
                hand = shoulder + new Vector3(0.13f, -(upper + lower) * 0.82f, sideSign * 0.13f)
                    + new Vector3((hand.x - 0.28f) * 0.35f, 0f, 0f);
                elbow = shoulder + new Vector3(0.06f, -upper * 0.8f, sideSign * 0.18f);
            }
            hand = Reach(shoulder, hand, upper, lower);
            elbow = Bend(shoulder, hand, upper, lower, elbow - shoulder);
            Joint(upperArm, lowerArm, shoulder, elbow);
            Joint(lowerArm, fist, elbow, hand);
            bones[fist].SetPositionAndRotation(space.TransformPoint(hand), bones[lowerArm].rotation *
                Quaternion.Inverse(restRotation[lowerArm]) * restRotation[fist]);
        }

        private static Vector3 Reach(Vector3 start, Vector3 target, float upper, float lower)
        {
            Vector3 delta = target - start;
            float distance = delta.magnitude;
            Vector3 direction = distance > 0.0001f ? delta / distance : Vector3.down;
            return start + direction * Mathf.Clamp(distance, Mathf.Abs(upper - lower) + 0.001f, upper + lower - 0.001f);
        }
        internal void Apply(RiderLook look)
        {
            foreach (var material in materials) RiderShading.Apply(material.Key, material.Value, look.toon);
        }
        public void Dispose()
        {
            instance.SetActive(false);
            Object.Destroy(instance);
            foreach (var material in materials.Keys) Object.Destroy(material);
        }
    }
}

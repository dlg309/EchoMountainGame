using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace EchoMountain.Riding
{
    // A frozen copy of the equipped pose; never moves the live rider or its physics.
    internal sealed class MenuRiderPreview : IDisposable
    {
        private readonly GameObject root;
        private readonly Camera camera;
        private readonly RenderTexture target;
        private readonly List<Mesh> meshes = new();

        internal MenuRiderPreview(Transform board)
        {
            root = new GameObject("Menu equipped rider preview");
            root.transform.position = new Vector3(11000f, 11000f, 11000f);
            var rig = board.parent.Find("Segmented rider");
            foreach (var source in rig.GetComponentsInChildren<Renderer>())
            {
                if (!source.enabled) continue;
                Mesh mesh;
                if (source is SkinnedMeshRenderer skin)
                {
                    mesh = new Mesh(); skin.BakeMesh(mesh, true); meshes.Add(mesh);
                }
                else mesh = source.GetComponent<MeshFilter>()?.sharedMesh;
                if (mesh) Copy(source, mesh, board);
            }
            foreach (var source in board.GetComponentsInChildren<MeshRenderer>())
            {
                var mesh = source.GetComponent<MeshFilter>()?.sharedMesh;
                if (mesh && source.enabled) Copy(source, mesh, board);
            }
            camera = new GameObject("Menu portrait camera").AddComponent<Camera>();
            camera.transform.SetParent(root.transform, false);
            camera.transform.localPosition = new Vector3(2.7f, 1.5f, -3.3f);
            camera.transform.LookAt(root.transform.position + Vector3.up * 0.65f);
            camera.enabled = false; camera.cullingMask = 1 << 30;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = MountainUiTheme.Canvas;
            camera.orthographic = true; camera.orthographicSize = 1.05f;
            camera.nearClipPlane = 0.1f; camera.farClipPlane = 12f;
            target = new RenderTexture(640, 720, 24) { name = "Equipped rider portrait" };
            target.Create();
        }

        private void Copy(Renderer source, Mesh mesh, Transform board)
        {
            var part = new GameObject(source.name) { layer = 30 };
            part.transform.SetParent(root.transform, false);
            part.transform.localPosition = Quaternion.Inverse(board.rotation) * (source.transform.position - board.position);
            part.transform.localRotation = Quaternion.Inverse(board.rotation) * source.transform.rotation;
            part.transform.localScale = source.transform.lossyScale;
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = part.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = source.sharedMaterials;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
        }

        internal Texture Render()
        {
            RenderPipeline.SubmitRenderRequest(camera, new RenderPipeline.StandardRequest { destination = target });
            return target;
        }

        public Texture Texture => target;

        public void Dispose()
        {
            root.SetActive(false); Object.Destroy(root);
            target.Release(); Object.Destroy(target);
            foreach (var mesh in meshes) Object.Destroy(mesh);
        }
    }
}

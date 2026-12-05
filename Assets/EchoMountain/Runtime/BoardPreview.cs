using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace EchoMountain.Riding
{
    // Shares the live deck's meshes and materials; owns only preview objects and the target.
    public sealed class BoardPreview : IDisposable
    {
        private readonly GameObject root;
        private readonly Transform turntable;
        private readonly Camera camera;
        private readonly RenderTexture target;


        public BoardPreview(Transform board)
        {
            root = new GameObject("Customization board preview");
            root.transform.position = new Vector3(10000f, 10000f, 10000f);
            turntable = new GameObject("Rotating deck").transform;
            turntable.SetParent(root.transform, false);
            var deck = new GameObject("Deck");
            deck.transform.SetParent(turntable, false);
            deck.transform.localScale = board.lossyScale;
            CopyMesh(board, deck.transform);
            var graphics = board.Find("Board graphics");
            if (graphics)
            {
                var surface = new GameObject("Graphics").transform;
                surface.SetParent(deck.transform, false);
                CopyMesh(graphics, surface);
            }
            foreach (var source in board.parent.GetComponentsInChildren<MeshRenderer>())
            {
                if (!source.name.EndsWith("binding", StringComparison.OrdinalIgnoreCase)) continue;
                var part = new GameObject(source.name).transform; part.SetParent(turntable, false);
                part.localPosition = Quaternion.Inverse(board.rotation) * (source.transform.position - board.position);
                part.localRotation = Quaternion.Inverse(board.rotation) * source.transform.rotation;
                part.localScale = source.transform.lossyScale;
                CopyMesh(source.transform, part);
            }
            camera = new GameObject("Board preview camera").AddComponent<Camera>();
            camera.transform.SetParent(root.transform, false);
            camera.transform.localPosition = new Vector3(0f, 0f, -4f);
            camera.transform.localRotation = Quaternion.identity;
            camera.enabled = false;
            camera.cullingMask = 1 << 31;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = MountainUiTheme.Canvas;
            camera.orthographic = true;
            camera.orthographicSize = 1.0f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 10f;
            target = new RenderTexture(900, 900, 24) { name = "Board preview" };
            target.Create();
        }

        private static void CopyMesh(Transform source, Transform destination)
        {
            destination.gameObject.layer = 31;
            destination.gameObject.AddComponent<MeshFilter>().sharedMesh = source.GetComponent<MeshFilter>().sharedMesh;
            var renderer = destination.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = source.GetComponent<MeshRenderer>().sharedMaterials;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        private Vector2 drag;
        private bool dragging, manual;
        public void HandleInput(Rect area)
        {
            var e = Event.current;
            if (e.type == EventType.MouseDown && e.button == 0 && area.Contains(e.mousePosition))
            { dragging = true; manual = true; e.Use(); }
            if (e.type == EventType.MouseDrag && dragging)
            { drag += e.delta * 0.8f; e.Use(); }
            if (e.rawType == EventType.MouseUp) dragging = false;
            if (e.type == EventType.MouseDown && e.button == 1 && area.Contains(e.mousePosition))
            { manual = false; drag = Vector2.zero; e.Use(); }
        }
        public Texture Render(float unscaledTime)
        {
            if (target)
            {
                // The long axis is tilted across the card, with a full roll exposing both faces.
                turntable.localRotation = Quaternion.AngleAxis(75f, Vector3.forward) * Quaternion.Euler(-70f, 0f, 0f)
                    * Quaternion.AngleAxis(manual ? drag.x : unscaledTime * 38f, Vector3.forward) * Quaternion.AngleAxis(drag.y, Vector3.right);
                var renderers = turntable.GetComponentsInChildren<MeshRenderer>();
                if (renderers.Length > 0)
                {
                    Bounds bounds = renderers[0].bounds;
                    foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
                    camera.transform.position = bounds.center + Vector3.back * 4f;
                    camera.orthographicSize = Mathf.Max(0.45f, Mathf.Max(bounds.size.y, bounds.size.x) * 0.59f);
                }
                RenderPipeline.SubmitRenderRequest(camera, new RenderPipeline.StandardRequest { destination = target });

            }
            return target;
        }

        public Texture Texture => target;

        public void Dispose()
        {
            root.SetActive(false);
            Object.Destroy(root);
            target.Release();
            Object.Destroy(target);
        }
    }
}

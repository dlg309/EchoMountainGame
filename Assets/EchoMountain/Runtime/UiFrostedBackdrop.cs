using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace EchoMountain.Riding
{
    // A bounded, low-resolution world-only render: never captures or recursively blurs the UI.
    [DefaultExecutionOrder(10000)]
    public sealed class UiFrostedBackdrop : MonoBehaviour
    {
        public static RenderTexture Texture { get; private set; }
        private Camera snapshot;
        private RenderTexture source, temporary, blurred;
        private Material blur;
        private float nextFrame;

        private void LateUpdate()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || Time.unscaledTime < nextFrame) return;
            var main = Camera.main;
            if (!main || !main.enabled) return;
            if (!snapshot)
            {
                var shader = Resources.Load<Shader>("AlpineUiBlur");
                if (!shader || !shader.isSupported) return;
                blur = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
                snapshot = new GameObject("Alpine UI backdrop camera").AddComponent<Camera>();
                snapshot.transform.SetParent(transform, false);
                source = Target("World snapshot"); temporary = Target("UI blur intermediate"); blurred = Target("Frosted alpine backdrop");
            }
            nextFrame = Time.unscaledTime + 0.125f;
            snapshot.CopyFrom(main); snapshot.enabled = false;
            snapshot.targetTexture = null;
            snapshot.cullingMask &= ~((1 << 30) | (1 << 31));
            snapshot.transform.SetPositionAndRotation(main.transform.position, main.transform.rotation);
            var data = snapshot.GetUniversalAdditionalCameraData();
            data.renderShadows = false; data.renderPostProcessing = false;
            RenderPipeline.SubmitRenderRequest(snapshot, new RenderPipeline.StandardRequest { destination = source });
            blur.SetVector("_BlurStep", new Vector4(12f / Screen.width, 0f, 0f, 0f));
            Graphics.Blit(source, temporary, blur);
            blur.SetVector("_BlurStep", new Vector4(0f, 12f / Screen.height, 0f, 0f));
            Graphics.Blit(temporary, blurred, blur);
            Texture = blurred;
        }

        private static RenderTexture Target(string name)
        {
            var target = new RenderTexture(320, 180, 16) { name = name, filterMode = FilterMode.Bilinear };
            target.Create(); return target;
        }

        private void OnDisable()
        {
            if (Texture == blurred) Texture = null;
            if (snapshot) Destroy(snapshot.gameObject);
            if (blur) Destroy(blur);
            foreach (var target in new[] { source, temporary, blurred }) if (target) { target.Release(); Destroy(target); }
            snapshot = null; source = temporary = blurred = null; blur = null;
        }
    }
}

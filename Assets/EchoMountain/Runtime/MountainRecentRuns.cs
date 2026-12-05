using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace EchoMountain.Riding
{
    public enum CustomizationTab { Riders, BoardCustomizer }
    [System.Serializable]
    public sealed class BoardPartSlot
    {
        public string id, displayName;
        public Material material;
        public Mesh mesh;
        public bool isPlaceholder = true;
    }
    public sealed partial class MountainRun
    {
        private readonly Dictionary<int, RunRecording> recentRuns = new();
        private float recentTime;
        private uint recentReset;
        private bool recentCapturing;
        private CustomizationTab customizationTab;
        private readonly BoardPartSlot[] boardSlots = {
            new() { id = "deck", displayName = "Deck shape" },
            new() { id = "graphic", displayName = "Graphic" },
            new() { id = "bindings", displayName = "Bindings" }
        };
        private Camera vistaCamera;
        private bool vistaRendered;
        private RenderTexture vistaTexture;
        public bool HasRecentRun(int index) => recentRuns.ContainsKey(index);
        private void BeginRecentRun()
        {
            recentTime = 0f; recentReset = rider.ResetCount; recentCapturing = true;
            Replay.BeginCapture();
        }
        private void TickRecentRecording()
        {
            if (!Replay) return;
            if (recentReset != rider.ResetCount || rider.IsRecovering)
            {
                FinalizeRecentRun();
                if (!rider.IsRecovering) BeginRecentRun();
                return;
            }
            if (!recentCapturing) BeginRecentRun();
            recentTime += Time.fixedDeltaTime;
            Replay.Capture(recentTime);
            if (recentTime >= 170f) { FinalizeRecentRun(); BeginRecentRun(); }
        }
        private void FinalizeRecentRun()
        {
            if (!IsFreeRoam || !Replay || !recentCapturing) return;
            recentCapturing = false;
            Replay.Clip.Seal();
            if (Replay.Clip.CanReplay && Replay.Clip.Duration >= 0.5f) recentRuns[dropIn] = Replay.Clip;
        }
        private GUIStyle workshopValue;
        private void DrawBoardDraft(float x, float y)
        {
            workshopValue ??= new GUIStyle(copy) { fontSize = 16, alignment = TextAnchor.MiddleCenter };
            workshopValue.normal.textColor = MountainUiTheme.Ink;
            GUI.Label(new Rect(x + 30f, y + 172f, 520f, 35f), "BOARD WORKSHOP", eyebrow);
            string[] labels = { "Deck shape", "Graphic", "Bindings" };
            for (int i = 0; i < 3; i++)
            {
                float row = y + 230f + i * 88f;
                MountainUiTheme.Glass(new Rect(x + 28f, row, 530f, 66f));
                GUI.Label(new Rect(x + 43f, row + 19f, 170f, 28f), labels[i], copy);
                bool draft = i == 0;
                GUI.enabled = !draft;
                if (GUI.Button(new Rect(x + 215f, row + 13f, 38f, 38f), "<", button)) ChangeWorkshop(i, -1);
                string value = draft ? "Twin-tip / draft" : RiderCustomization.DeckNames[i == 1 ? Customization.Look.topside : Customization.Look.bindings];
                GUI.Label(new Rect(x + 269f, row + 19f, 222f, 28f), value, workshopValue);
                if (GUI.Button(new Rect(x + 507f, row + 13f, 38f, 38f), ">", button)) ChangeWorkshop(i, 1);
                GUI.enabled = true;
            }
        }
        private void ChangeWorkshop(int slot, int direction)
        {
            var look = Customization.Look.Copy();
            if (slot == 1) { look.topside = (look.topside + direction + RiderCustomization.DeckNames.Length) % RiderCustomization.DeckNames.Length; look.underside = look.topside; }
            if (slot == 2) look.bindings = (look.bindings + direction + RiderCustomization.DeckNames.Length) % RiderCustomization.DeckNames.Length;
            Customization.Set(look); GetComponent<LabRiderVisual>()?.ApplyCustomization(look);
            boardPreview?.Dispose(); boardPreview = null;
        }
        private void DrawVista(Rect area)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (!vistaTexture)
            {
                vistaTexture = new RenderTexture(1600, 900, 24) { name = "Sunset Basin panorama" };
                vistaTexture.Create();
                vistaCamera = new GameObject("Menu mountain vista").AddComponent<Camera>();
                vistaCamera.enabled = false; vistaCamera.clearFlags = CameraClearFlags.Skybox;
                vistaCamera.farClipPlane = 3200f; vistaCamera.fieldOfView = 68f;
                vistaCamera.cullingMask = ~((1 << 30) | (1 << 31));
                vistaCamera.transform.position = new Vector3(-70f, 270f, 110f);
                vistaCamera.transform.LookAt(new Vector3(20f, 130f, 540f));
            }
            GUI.DrawTexture(area, vistaTexture, ScaleMode.ScaleAndCrop);
        }
        private void RenderVista()
        {
            if (vistaCamera && vistaTexture && bootMenu && !vistaRendered)
            {
                RenderPipeline.SubmitRenderRequest(vistaCamera, new RenderPipeline.StandardRequest { destination = vistaTexture });
                vistaRendered = true;
            }
        }
        private void ReleaseVista()
        {
            if (vistaCamera) Destroy(vistaCamera.gameObject);
            if (vistaTexture) { vistaTexture.Release(); Destroy(vistaTexture); }
        }
    }
}

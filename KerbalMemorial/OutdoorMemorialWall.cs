using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Object;
using static KerbalMemorial.RegisterToolbar;

namespace KerbalMemorial
{
    // Clone the wall model, not a Part prefab. It is static KSC scenery and
    // must not register a vessel, add crew, or run any PartModule lifecycle.
    internal enum MemorialWallShape
    {
        Flat,
        Curved,
        ShallowCurved,
        Convex,
        ShallowConvex,
        DeepConvex,
        ThreeQuarterConvex,
        SevenEighthsConvex
    }

    internal sealed class OutdoorMemorialWall : IDisposable
    {
        internal const float ModelWidth = 6.24f;
        internal static float BaseOffset(int rows) { return rows == 6 ? 2.45f : 1.6677734375f; }
        internal static float CurveDepth(MemorialWallShape shape)
        {
            if (shape == MemorialWallShape.Convex) return -.5f;
            if (shape == MemorialWallShape.ShallowConvex) return -.25f;
            if (shape == MemorialWallShape.DeepConvex) return -.75f;
            if (shape == MemorialWallShape.ThreeQuarterConvex) return -.375f;
            if (shape == MemorialWallShape.SevenEighthsConvex) return -.4375f;
            if (shape == MemorialWallShape.ShallowCurved)
                return .25f;
            return shape == MemorialWallShape.Curved ? .5f : 0f;
        }

        private readonly Transform parent;
        private readonly float scale;
        private readonly MemorialWallShape shape;
        private readonly bool expandLeft;
        private readonly int rows;
        private readonly List<Section> sections = new List<Section>();
        internal int PageCount { get; private set; } = 1;
        internal int SectionCount { get { return sections.Count; } }
        private bool failed;

        internal OutdoorMemorialWall(Transform parent, float scale,
            MemorialWallShape shape, bool expandLeft, int rows)
        {
            this.parent = parent;
            this.scale = scale;
            this.shape = shape;
            this.expandLeft = expandLeft;
            this.rows = rows == 6 ? 6 : 3;
            AddSection();
        }

        // The authored curve is faceted, not circular. Match the end tangents
        // of consecutive identical sections to continue its curvature.
        private float Turn
        {
            get
            {
                // Last interior facet boundary from the six plaque columns.
                float edge = -3f + (84f + 145f + 4.5f * 318f) * 6f / 2048f;
                return 2f * Mathf.Atan(CurveDepth(shape) * (3f + edge) / 9f) * Mathf.Rad2Deg;
            }
        }
        private int MaxSections
        {
            get { return shape == MemorialWallShape.Flat ? int.MaxValue : Mathf.Max(1, Mathf.FloorToInt(360f / Mathf.Abs(Turn)) - 1); }
        }
        private void AddSection()
        {
            int index = sections.Count;
            float sign = expandLeft ? -1f : 1f;
            float turn = Turn;
            Quaternion rotation = Quaternion.AngleAxis(sign * turn * index, Vector3.up);
            Vector3 position = Vector3.zero;
            if (index > 0)
            {
                Section previous = sections[index - 1];
                Quaternion prior = previous.Rotation;
                // Gap is measured along the common tangent, scaled with the model.
                float edgeDepth = CurveDepth(shape) * (1f + .12f * (3f + (-3f + (84f + 145f + 4.5f * 318f) * 6f / 2048f)) / 9f);
                Vector3 end = new Vector3(sign * ModelWidth / 2f, 0f, -edgeDepth);
                Vector3 start = new Vector3(-sign * ModelWidth / 2f, 0f, -edgeDepth);
                Vector3 gap = Quaternion.AngleAxis(sign * turn * (index - .5f), Vector3.up) * Vector3.right * (sign * .5f);
                position = previous.Position + scale * (prior * end - rotation * start + gap);
            }
            sections.Add(new Section(parent, scale, shape, position, rotation, rows));
        }
        internal void Refresh(ref int page)
        {
            if (failed || KrashIntegration.IsSimulationActive) return;
            var tracker = CasualtyTracker.Instance;
            if (tracker == null || !tracker.IsReady)
            {
                foreach (Section section in sections) section.Clear();
                return;
            }
            try
            {
                var records = Ledger.WallFatalities(tracker.VisibleRecords());
                int needed = Math.Max(1, (records.Count + rows * 6 - 1) / (rows * 6));
                int limit = MaxSections;
                PageCount = (needed - 1) / limit + 1;
                page = Math.Max(0, Math.Min(PageCount - 1, page));
                int first = page * limit;
                int count = Math.Min(limit, needed - first);
                if (sections.Count != count)
                    Log.Info("[KerbalMemorial] Outdoor expansion: " + records.Count + " fatalities; " + count + " physical sections required; existing " + sections.Count);
                while (sections.Count < count) AddSection();
                while (sections.Count > count)
                {
                    int last = sections.Count - 1;
                    sections[last].Dispose();
                    sections.RemoveAt(last);
                }
                for (int i = 0; i < sections.Count; i++)
                    sections[i].Refresh(records, first + i, CasualtyTracker.Options.alternateWallTheme);
            }
            catch (Exception e)
            {
                foreach (Section section in sections) section.Clear();
                failed = true;
                Log.Warning("[KerbalMemorial] Outdoor memorial sections: " + e);
            }
        }
        public void Dispose()
        {
            foreach (Section section in sections) section.Dispose();
            sections.Clear();
        }

        private sealed class Section : IDisposable
        {
            internal readonly Vector3 Position;
            internal readonly Quaternion Rotation;
            private static string ModelName(MemorialWallShape shape)
            {
                if (shape == MemorialWallShape.Convex) return "modelConvex";
                if (shape == MemorialWallShape.ShallowConvex) return "modelShallowConvex";
                if (shape == MemorialWallShape.DeepConvex) return "modelDeepConvex";
                if (shape == MemorialWallShape.ThreeQuarterConvex) return "modelThreeQuarterConvex";
                if (shape == MemorialWallShape.SevenEighthsConvex) return "modelSevenEighthsConvex";
                if (shape == MemorialWallShape.ShallowCurved)
                    return "modelShallowCurved";
                return shape == MemorialWallShape.Curved ? "modelCurved" : "model";
            }
            private const string ModelPath = "KerbalMemorial/Parts/MemorialWall/";
            private readonly GameObject root;
            private readonly GameObject model;
            private readonly Material material;
            private readonly Texture2D classic, alternate;
            private readonly MemorialPlaqueRenderer plaques;
            internal Section(Transform parent, float scale, MemorialWallShape shape, Vector3 position, Quaternion rotation, int rows)
            {
                Position = position;
                Rotation = rotation;
                try
                {
                    GameDatabase db = GameDatabase.Instance;
                    string path = ModelPath + (rows == 6 ? "SixRows/" : "ThreeRows/");
                    GameObject prefab = db.GetModelPrefab(path + ModelName(shape));
                    classic = db.GetTexture(path + "WallClassic", false);
                    alternate = db.GetTexture(path + "WallAlternate", false);
                    if (prefab == null || classic == null || alternate == null)
                        throw new InvalidOperationException("Outdoor memorial model or textures unavailable");
                    // Give each section its own independent placement transform.
                    root = new GameObject("KerbalMemorial section");
                    root.layer = FlightAccidentSigns.LocalSceneryLayer;
                    root.transform.SetParent(parent, false);
                    root.transform.localPosition = position;
                    root.transform.localRotation = rotation;
                    root.transform.localScale = Vector3.one * scale;
                    model = Instantiate(prefab);
                    model.transform.SetParent(root.transform, false);
                    model.transform.localPosition = Vector3.zero;
                    model.transform.localRotation = Quaternion.identity;
                    model.transform.localScale = Vector3.one;
                    foreach (Transform child in model.GetComponentsInChildren<Transform>(true))
                        child.gameObject.layer = FlightAccidentSigns.LocalSceneryLayer;
                    Shader shader = Shader.Find("KSP/Diffuse");
                    if (shader == null || !shader.isSupported)
                        shader = Shader.Find("Unlit/Texture");
                    if (shader == null || !shader.isSupported)
                        throw new InvalidOperationException("Outdoor memorial shader unavailable");
                    material = new Material(shader);
                    material.name = "Kerbal Memorial outdoor wall material";
                    material.mainTexture = classic;
                    material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Geometry;
                    if (material.HasProperty("_Color"))
                        material.color = Color.white;
                    foreach (MeshRenderer renderer in model.GetComponentsInChildren<MeshRenderer>(true))
                        renderer.sharedMaterial = material;
                    Collider[] colliders = model.GetComponentsInChildren<Collider>(true);
                    foreach (Collider collider in colliders)
                    {
                        collider.gameObject.layer = FlightAccidentSigns.LocalSceneryLayer;
                        collider.isTrigger = false;
                        collider.enabled = true;
                    }
                    var anchors = new Dictionary<string, Transform>(StringComparer.Ordinal);
                    foreach (Transform child in model.GetComponentsInChildren<Transform>(true))
                    {
                        if (child.name.StartsWith("Plaque_", StringComparison.Ordinal))
                            anchors[child.name] = child;
                    }
                    plaques = new MemorialPlaqueRenderer(name => anchors.TryGetValue(name, out Transform anchor) ? anchor : null, rows * 6);
                    model.SetActive(true);
                    Log.Info("[KerbalMemorial] Outdoor section created at local " + position +
                        "; world " + root.transform.position + "; rotation " + rotation.eulerAngles +
                        "; colliders=" + colliders.Length + "; scenery layer=" + FlightAccidentSigns.LocalSceneryLayer);
                }
                catch
                {
                    Dispose();
                    throw;
                }
            }

            internal void Clear() { plaques.ClearSlots(); }
            internal void Refresh(List<Casualty> records, int page, bool industrial)
            {
                material.mainTexture = industrial ? alternate : classic;
                plaques.Refresh(records, page, industrial);
            }

            public void Dispose()
            {
                if (plaques != null)
                    plaques.Dispose();
                if (model != null)
                {
                    model.SetActive(false);
                    Destroy(model);
                }
                if (root != null)
                    Destroy(root);
                if (material != null)
                    Destroy(material);
                // The database owns the model prefab and both atlas textures.
            }
        }
    }
}

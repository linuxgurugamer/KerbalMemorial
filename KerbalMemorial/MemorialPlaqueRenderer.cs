using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using static KerbalMemorial.RegisterToolbar;
using static UnityEngine.Object;

namespace KerbalMemorial
{
    // Shared renderer for actual vessel parts and scene-only KSC memorials.
    internal sealed class MemorialPlaqueRenderer : IDisposable
    {
        private const int Columns = 6;
        private const int LetteringFontSize = 64;
        private const string ReferenceName = "Jebediah Kerman";
        private const string ReferenceDate = "Year 1, Day 123";
        private const string ReferenceHeight = "Hg";
        private const string ReferenceInscription = "Forever among the stars, remembered.";
        internal const int Capacity = 18;
        private const float Width = .791015625f;
        private const float Height = .380859375f;
        private const string RootName = "KerbalMemorialRuntimePlaque";
        private const string Prefix = "[KerbalMemorial] Wall renderer: ";

        private sealed class Slot
        {
            internal Transform Anchor;
            internal GameObject Root;
            internal Texture2D Portrait;
            internal Material PortraitMaterial;
            internal Mesh NameMesh, DateMesh, InscriptionMesh;
            internal MeshRenderer NameRenderer, DateRenderer, InscriptionRenderer;
            internal string Id, Name, Date, Inscription, PortraitData;
            internal bool Alternate;
        }

        private readonly Slot[] slots;
        private Texture2D classic, alternate, whiteLetteringAtlas;
        private Material classicMaterial, alternateMaterial, letteringMaterial;
        private Mesh quad;
        private Shader shader;
        private Font font;
        private bool resourcesAttempted;
        private bool letteringDirty;
        private bool fontSubscribed;

        private struct Glyph
        {
            internal CharacterInfo Info;
            internal float X;
        }

        private sealed class LetteringLine
        {
            internal readonly List<Glyph> Glyphs = new List<Glyph>();
            internal float Left, Right, Bottom, Top;
            internal float Width { get { return Right - Left; } }
        }

        internal MemorialPlaqueRenderer(Func<string, Transform> findAnchor, int capacity = Capacity)
        {
            slots = new Slot[capacity];
            int found = 0;
            for (int i = 0; i < slots.Length; i++)
            {
                string name = string.Format("Plaque_{0:00}_{1:00}", i / Columns + 1, i % Columns + 1);
                Transform anchor = findAnchor(name);
                slots[i] = new Slot { Anchor = anchor };
                if (anchor == null)
                    continue;
                found++;
                // Editor copies can contain cloned visual children. Never take
                // ownership of their shared textures/materials; just remove them.
                for (int j = anchor.childCount - 1; j >= 0; j--)
                {
                    GameObject child = anchor.GetChild(j).gameObject;
                    if (child.name != RootName)
                        continue;
                    child.SetActive(false);
                    Destroy(child);
                }
            }
            if (found != slots.Length)
                Log.Warning(Prefix + "Found " + found + " of " + slots.Length + " plaque anchors");
        }

        internal void Refresh(List<Casualty> records, int page, bool industrial)
        {
            int start = page * slots.Length;
            for (int i = 0; i < slots.Length; i++)
            {
                Slot slot = slots[i];
                if (slot == null || slot.Anchor == null)
                    continue;
                int index = start + i;
                if (index >= records.Count)
                {
                    Clear(slot);
                    continue;
                }
                Casualty record = records[index];
                string name = string.IsNullOrEmpty(record.Name) ? "Unknown" : record.Name;
                double ut = record.DeathUT >= 0 ? record.DeathUT : record.UT;
                string date = ut < 0 || double.IsNaN(ut) || double.IsInfinity(ut) ? "Date unknown" : KSPUtil.PrintDateCompact(ut, false);
                string inscription = Inscriptions.Display(record);
                string data = record.PortraitPng ?? "";
                if (slot.Root != null && slot.Id == record.Id && slot.Name == name && slot.Date == date &&
                    slot.Inscription == inscription && slot.PortraitData == data && slot.Alternate == industrial)
                    continue;

                EnsureResources();
                Clear(slot);
                Build(slot, name, date, inscription, data, industrial);
                slot.Id = record.Id;
                slot.Name = name;
                slot.Date = date;
                slot.Inscription = inscription;
                slot.PortraitData = data;
                slot.Alternate = industrial;
                letteringDirty = true;
            }
            if (letteringDirty && font != null)
                RefreshLettering();
        }

        private void EnsureResources()
        {
            if (resourcesAttempted)
                return;
            resourcesAttempted = true;
            shader = Shader.Find("Unlit/Texture");
            if (shader == null)
                shader = Shader.Find("KSP/Diffuse");
            if (shader == null)
                throw new InvalidOperationException("No plaque texture shader available");
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (font == null)
                throw new InvalidOperationException("No built-in plaque font available");
            Font.textureRebuilt += OnFontTextureRebuilt;
            fontSubscribed = true;
            // Unity's GUI/Text Shader may use ZTest Always. Use a world-space
            // sprite shader, which supports glyph alpha and vertex colors and
            // tests against the depth written by the solid wall and plaques.
            Shader letteringShader = Shader.Find("Sprites/Default");
            if (letteringShader == null || !letteringShader.isSupported)
                letteringShader = Shader.Find("Unlit/Transparent");
            if (letteringShader == null || !letteringShader.isSupported)
                throw new InvalidOperationException("No depth-tested plaque lettering shader available");
            letteringMaterial = new Material(letteringShader);
            letteringMaterial.name = "KM depth-tested plaque lettering";
            if (letteringMaterial.HasProperty("_Color"))
                letteringMaterial.color = Color.white;
            letteringMaterial.renderQueue = (int)RenderQueue.Transparent;
            classic = LoadArtwork("IndividualClassic");
            alternate = LoadArtwork("IndividualAlternate");
            classicMaterial = CreateMaterial(classic, "KM plaque bronze");
            alternateMaterial = CreateMaterial(alternate, "KM plaque steel");
            // Front is local -Z, with texture top toward +Y. No rear face or collider.
            quad = new Mesh { name = "KM plaque quad" };
            quad.vertices = new[] { new Vector3(-.5f, -.5f, 0), new Vector3(-.5f, .5f, 0), new Vector3(.5f, .5f, 0), new Vector3(.5f, -.5f, 0) };
            quad.normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back };
            quad.uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right };
            quad.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            quad.RecalculateBounds();
        }

        private static Texture2D LoadArtwork(string name)
        {
            using (Stream stream = typeof(MemorialPlaqueRenderer).Assembly.GetManifestResourceStream("KerbalMemorial.Artwork." + name + ".png"))
            {
                if (stream == null)
                    throw new InvalidOperationException("Missing plaque artwork: " + name);
                using (var buffer = new MemoryStream())
                {
                    stream.CopyTo(buffer);
                    var texture = new Texture2D(2, 2, TextureFormat.RGBA32, true);
                    if (!texture.LoadImage(buffer.ToArray(), true))
                    {
                        Destroy(texture);
                        throw new InvalidOperationException("Cannot load plaque artwork: " + name);
                    }
                    texture.name = name;
                    texture.wrapMode = TextureWrapMode.Clamp;
                    texture.filterMode = FilterMode.Trilinear;
                    return texture;
                }
            }
        }

        private Material CreateMaterial(Texture2D texture, string name)
        {
            var material = new Material(shader) { name = name, mainTexture = texture };
            material.renderQueue = (int)RenderQueue.Geometry;
            if (material.HasProperty("_Color"))
                material.color = Color.white;
            return material;
        }

        private void Build(Slot slot, string name, string date, string inscription, string data, bool industrial)
        {
            slot.Root = new GameObject(RootName);
            slot.Root.layer = slot.Anchor.gameObject.layer;
            Transform root = slot.Root.transform;
            root.SetParent(slot.Anchor, false);
            // The anchor is already just forward of the raised mounting frame.
            // Preserve that offset, and keep the portrait/text above the artwork.
            root.localPosition = new Vector3(0f, 0f, -.006f);
            var area = new Rect(0f, 0f, 1f, 1f);
            AddQuad(root, "Plaque artwork", area, 0f, industrial ? alternateMaterial : classicMaterial);
            Rect picture = industrial ? new Rect(.071f, .103f, .176f, .416f) : new Rect(.088f, .095f, .165f, .409f);
            Color ink = Color.white;

            slot.Portrait = PortraitCache.Decode(data);
            if (slot.Portrait != null)
            {
                slot.PortraitMaterial = CreateMaterial(slot.Portrait, "KM plaque portrait");
                float ratio = slot.Portrait.width / (float)slot.Portrait.height;
                float fittedWidth = Mathf.Min(picture.width, picture.height * Height * ratio / Width);
                float fittedHeight = fittedWidth * Width / (Height * ratio);
                Rect fitted = new Rect(picture.center.x - fittedWidth / 2f, picture.center.y - fittedHeight / 2f, fittedWidth, fittedHeight);
                AddQuad(root, "Portrait", fitted, -.008f, slot.PortraitMaterial);
            }
            else
                AddText(root, "No\nportrait", picture, ink, false);

            // Use fixed-baseline glyph meshes for the two single-line labels.
            // They are built together after the font has all required glyphs.
            slot.NameMesh = CreateLettering(root, "Plaque name", out slot.NameRenderer);
            slot.DateMesh = CreateLettering(root, "Plaque date", out slot.DateRenderer);
            slot.InscriptionMesh = CreateLettering(root, "Plaque inscription", out slot.InscriptionRenderer);
        }

        private static Vector3 Center(Rect area, float z)
        {
            return new Vector3((area.center.x - .5f) * Width, (.5f - area.center.y) * Height, z);
        }

        private void AddQuad(Transform parent, string name, Rect area, float z, Material material)
        {
            var child = new GameObject(name);
            child.layer = parent.gameObject.layer;
            child.transform.SetParent(parent, false);
            child.transform.localPosition = Center(area, z);
            child.transform.localScale = new Vector3(area.width * Width, area.height * Height, 1f);
            child.AddComponent<MeshFilter>().sharedMesh = quad;
            MeshRenderer renderer = child.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        private Mesh CreateLettering(Transform parent, string name, out MeshRenderer renderer)
        {
            var child = new GameObject(name);
            child.layer = parent.gameObject.layer;
            child.transform.SetParent(parent, false);
            child.transform.localPosition = new Vector3(0f, 0f, -.016f);
            var mesh = new Mesh { name = name };
            child.AddComponent<MeshFilter>().sharedMesh = mesh;
            renderer = child.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = letteringMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return mesh;
        }

        private void OnFontTextureRebuilt(Font changedFont)
        {
            // Dynamic font UVs can move when Unity rebuilds its atlas. Do not
            // request glyphs recursively from this callback; refresh as a batch.
            if (changedFont == font)
                letteringDirty = true;
        }

        private static string SingleLine(string value)
        {
            return (value ?? "").Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
        }

        private LetteringLine MeasureLine(string value, FontStyle style = FontStyle.Bold)
        {
            var line = new LetteringLine();
            float pen = 0f;
            foreach (char character in SingleLine(value))
            {
                CharacterInfo info;
                if (!font.GetCharacterInfo(character, out info, LetteringFontSize, style) &&
                    !font.GetCharacterInfo('?', out info, LetteringFontSize, style))
                    continue;
                if (info.maxX > info.minX && info.maxY > info.minY)
                {
                    line.Glyphs.Add(new Glyph { Info = info, X = pen });
                    line.Left = Mathf.Min(line.Left, pen + info.minX);
                    line.Right = Mathf.Max(line.Right, pen + info.maxX);
                    line.Bottom = Mathf.Min(line.Bottom, info.minY);
                    line.Top = Mathf.Max(line.Top, info.maxY);
                }
                pen += info.advance;
            }
            line.Right = Mathf.Max(line.Right, pen);
            return line;
        }

        private void RefreshLettering()
        {
            // Request every visible name/date and reference glyph at once so
            // one slot cannot invalidate another slot's UVs mid-generation.
            var characters = new HashSet<char>(ReferenceName + ReferenceDate + ReferenceHeight + "?");
            var inscriptionCharacters = new HashSet<char>(ReferenceInscription + ReferenceHeight + "?");
            foreach (Slot slot in slots)
            {
                if (slot.Root == null)
                    continue;
                characters.UnionWith(SingleLine(slot.Name));
                characters.UnionWith(SingleLine(slot.Date));
                inscriptionCharacters.UnionWith(SingleLine(slot.Inscription));
            }
            font.RequestCharactersInTexture(new string(characters.ToArray()), LetteringFontSize, FontStyle.Bold);
            font.RequestCharactersInTexture(new string(inscriptionCharacters.ToArray()), LetteringFontSize, FontStyle.Normal);
            letteringDirty = false;
            RefreshWhiteLetteringAtlas();
            LetteringLine nameReference = MeasureLine(ReferenceName);
            LetteringLine dateReference = MeasureLine(ReferenceDate);
            LetteringLine heightReference = MeasureLine(ReferenceHeight);
            LetteringLine inscriptionReference = MeasureLine(ReferenceInscription, FontStyle.Normal);
            LetteringLine inscriptionHeight = MeasureLine(ReferenceHeight, FontStyle.Normal);
            foreach (Slot slot in slots)
            {
                if (slot.Root == null || slot.NameMesh == null || slot.DateMesh == null)
                    continue;
                bool industrial = slot.Alternate;
                Rect nameArea = industrial ? new Rect(.29f, .09f, .64f, .19f) : new Rect(.357f, .10f, .515f, .17f);
                Rect dateArea = industrial ? new Rect(.29f, .35f, .64f, .18f) : new Rect(.405f, .347f, .425f, .17f);
                Color ink = Color.white;
                BuildLettering(slot.NameMesh, MeasureLine(slot.Name), nameReference, heightReference, nameArea, ink);
                BuildLettering(slot.DateMesh, MeasureLine(slot.Date), dateReference, heightReference, dateArea, ink);
                slot.NameRenderer.sharedMaterial = letteringMaterial;
                slot.DateRenderer.sharedMaterial = letteringMaterial;
                Rect notes = industrial ? new Rect(.042f, .663f, .916f, .275f) : new Rect(.065f, .59f, .87f, .27f);
                notes.x += notes.width * .1f;
                notes.width *= .8f;
                BuildInscription(slot.InscriptionMesh, slot.Inscription, inscriptionReference, inscriptionHeight, notes, ink);
                slot.InscriptionRenderer.sharedMaterial = letteringMaterial;
            }
        }

        // Dynamic font atlases can contain black RGB channels with glyph coverage
        // stored only in alpha. Ordinary world-space shaders multiply the sampled
        // RGB by the tint, so a white tint alone cannot make those glyphs white.
        // Preserve the atlas layout and coverage, but explicitly supply white RGB.
        private void RefreshWhiteLetteringAtlas()
        {
            Texture source = font.material.mainTexture;
            if (source == null)
                return;

            Texture2D staging = null;
            RenderTexture temporary = null;
            RenderTexture previous = RenderTexture.active;
            try
            {
                Color32[] pixels = null;
                Texture2D readable = source as Texture2D;
                if (readable != null && readable.isReadable)
                {
                    try
                    {
                        pixels = readable.GetPixels32();
                    }
                    catch (UnityException)
                    {
                        // Some Unity font atlas formats cannot be read directly.
                    }
                }

                if (pixels == null || pixels.Length != source.width * source.height)
                {
                    temporary = RenderTexture.GetTemporary(source.width, source.height, 0,
                        RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
                    Graphics.Blit(source, temporary);
                    RenderTexture.active = temporary;
                    staging = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false, true);
                    staging.ReadPixels(new Rect(0f, 0f, source.width, source.height), 0, 0, false);
                    pixels = staging.GetPixels32();
                }

                for (int i = 0; i < pixels.Length; i++)
                    pixels[i] = new Color32(255, 255, 255, pixels[i].a);

                if (whiteLetteringAtlas == null || whiteLetteringAtlas.width != source.width ||
                    whiteLetteringAtlas.height != source.height)
                {
                    Texture2D oldAtlas = whiteLetteringAtlas;
                    whiteLetteringAtlas = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false, true);
                    whiteLetteringAtlas.name = "KM white plaque font atlas";
                    whiteLetteringAtlas.wrapMode = TextureWrapMode.Clamp;
                    whiteLetteringAtlas.filterMode = source.filterMode;
                    if (oldAtlas != null)
                        Destroy(oldAtlas);
                }

                whiteLetteringAtlas.SetPixels32(pixels);
                whiteLetteringAtlas.Apply(false, false);
                letteringMaterial.mainTexture = whiteLetteringAtlas;
            }
            catch (Exception ex)
            {
                // Keep glyph UVs valid even if a graphics backend rejects readback.
                letteringMaterial.mainTexture = source;
                Log.Warning(Prefix + "Could not create white lettering atlas: " + ex.Message);
            }
            finally
            {
                RenderTexture.active = previous;
                if (temporary != null)
                    RenderTexture.ReleaseTemporary(temporary);
                if (staging != null)
                    Destroy(staging);
            }
        }

        private static void BuildLettering(Mesh mesh, LetteringLine line, LetteringLine reference,
            LetteringLine heightReference, Rect area, Color ink)
        {
            mesh.Clear();
            if (line.Glyphs.Count == 0 || reference.Width <= 0f || heightReference.Top <= heightReference.Bottom)
                return;
            // Each label type has ONE vertical scale and ONE baseline per theme.
            // Reference width approximates the original size on a typical plaque.
            // Never use the actual name/date height or world-space bounds to
            // determine the scale or Y position. Only compress very long lines
            // horizontally, retaining the same cap height and baseline.
            float width = area.width * Width * .92f;
            float height = area.height * Height * .92f;
            float scaleY = Mathf.Min(width / reference.Width, height / (heightReference.Top - heightReference.Bottom));
            float scaleX = Mathf.Min(scaleY, width / Mathf.Max(1f, line.Width));
            Vector3 center = Center(area, 0f);
            float startX = center.x - (line.Left + line.Right) * .5f * scaleX;
            float baseline = center.y - (heightReference.Bottom + heightReference.Top) * .5f * scaleY;
            var vertices = new List<Vector3>();
            var uv = new List<Vector2>();
            var colors = new List<Color>();
            var triangles = new List<int>();
            AppendGlyphs(line, startX, baseline, scaleX, scaleY, ink, vertices, uv, colors, triangles);
            FinishLettering(mesh, vertices, uv, colors, triangles);
        }

        private void BuildInscription(Mesh mesh, string value, LetteringLine reference,
            LetteringLine heightReference, Rect area, Color ink)
        {
            mesh.Clear();
            if (string.IsNullOrWhiteSpace(value) || reference.Width <= 0f || heightReference.Top <= heightReference.Bottom)
                return;
            string[] wrapped = Wrap(value, 42).Trim().Split('\n');
            var lines = wrapped.Select(line => MeasureLine(line, FontStyle.Normal)).ToList();
            float width = area.width * Width * .92f;
            float height = area.height * Height * .92f;
            float glyphHeight = heightReference.Top - heightReference.Bottom;
            float lineStep = glyphHeight * 1.20f;
            float blockHeight = glyphHeight + (lines.Count - 1) * lineStep;
            // A shared font height and reference baseline prevent the actual
            // glyphs (or asynchronous TextMesh bounds) from shifting a label.
            float scaleY = Mathf.Min(width / reference.Width, height / blockHeight);
            float scaleX = Mathf.Min(scaleY, width / Mathf.Max(1f, lines.Max(line => line.Width)));
            Vector3 center = Center(area, 0f);
            float baseline = center.y + blockHeight * scaleY * .5f - heightReference.Top * scaleY;
            var vertices = new List<Vector3>();
            var uv = new List<Vector2>();
            var colors = new List<Color>();
            var triangles = new List<int>();
            foreach (LetteringLine line in lines)
            {
                float startX = center.x - (line.Left + line.Right) * .5f * scaleX;
                AppendGlyphs(line, startX, baseline, scaleX, scaleY, ink, vertices, uv, colors, triangles);
                baseline -= lineStep * scaleY;
            }
            FinishLettering(mesh, vertices, uv, colors, triangles);
        }

        private static void AppendGlyphs(LetteringLine line, float startX, float baseline, float scaleX, float scaleY,
            Color ink, List<Vector3> vertices, List<Vector2> uv, List<Color> colors, List<int> triangles)
        {
            foreach (Glyph glyph in line.Glyphs)
            {
                CharacterInfo info = glyph.Info;
                float left = startX + (glyph.X + info.minX) * scaleX;
                float right = startX + (glyph.X + info.maxX) * scaleX;
                float bottom = baseline + info.minY * scaleY;
                float top = baseline + info.maxY * scaleY;
                int first = vertices.Count;
                vertices.Add(new Vector3(left, bottom, 0f));
                vertices.Add(new Vector3(left, top, 0f));
                vertices.Add(new Vector3(right, top, 0f));
                vertices.Add(new Vector3(right, bottom, 0f));
                uv.Add(info.uvBottomLeft);
                uv.Add(info.uvTopLeft);
                uv.Add(info.uvTopRight);
                uv.Add(info.uvBottomRight);
                for (int i = 0; i < 4; i++)
                    colors.Add(ink);
                triangles.Add(first);
                triangles.Add(first + 1);
                triangles.Add(first + 2);
                triangles.Add(first);
                triangles.Add(first + 2);
                triangles.Add(first + 3);
            }
        }

        private static void FinishLettering(Mesh mesh, List<Vector3> vertices, List<Vector2> uv,
            List<Color> colors, List<int> triangles)
        {
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uv);
            mesh.SetColors(colors);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
        }

        private void AddText(Transform parent, string value, Rect area, Color color, bool bold)
        {
            if (string.IsNullOrWhiteSpace(value))
                return;
            // Measure the text at unit scale before parenting, so wall orientation
            // and part scaling cannot distort the fit calculation.
            var child = new GameObject("Plaque lettering");
            child.layer = parent.gameObject.layer;
            try
            {
                TextMesh text = child.AddComponent<TextMesh>();
                text.font = font;
                text.fontSize = 64;
                text.characterSize = 1f;
                text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
                text.anchor = TextAnchor.MiddleCenter;
                text.alignment = TextAlignment.Center;
                text.richText = false;
                text.color = color;
                text.text = value;
                MeshRenderer renderer = child.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = letteringMaterial;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                Bounds bounds = renderer.bounds;
                Vector3 position = Center(area, -.016f);
                float scale;
                if (bounds.size.x > .0001f && bounds.size.y > .0001f)
                {
                    scale = Mathf.Min(area.width * Width / bounds.size.x, area.height * Height / bounds.size.y) * .92f;
                    position.x -= bounds.center.x * scale;
                    position.y -= bounds.center.y * scale;
                }
                else
                {
                    // Bounds may not be available until Unity generates the mesh.
                    string[] lines = value.Split('\n');
                    int length = Math.Max(1, lines.Max(line => line.Length));
                    scale = Mathf.Min(area.width * Width / (length * .6f), area.height * Height / lines.Length) / 64f;
                }
                child.transform.SetParent(parent, false);
                child.transform.localPosition = position;
                child.transform.localScale = Vector3.one * scale;
            }
            catch
            {
                Destroy(child);
                throw;
            }
        }

        private static string Wrap(string value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "";
            var lines = new List<string>();
            foreach (string paragraph in value.Replace("\r", "").Split('\n'))
            {
                string remaining = paragraph.Trim();
                while (remaining.Length > maxLength)
                {
                    int split = remaining.LastIndexOf(' ', maxLength);
                    if (split <= 0)
                        split = maxLength;
                    lines.Add(remaining.Substring(0, split).TrimEnd());
                    remaining = remaining.Substring(split).TrimStart();
                }
                lines.Add(remaining);
            }
            return string.Join("\n", lines);
        }

        private static void Clear(Slot slot)
        {
            if (slot == null)
                return;
            if (slot.Root != null)
            {
                slot.Root.SetActive(false);
                Destroy(slot.Root);
            }
            if (slot.NameMesh != null)
                Destroy(slot.NameMesh);
            if (slot.DateMesh != null)
                Destroy(slot.DateMesh);
            if (slot.InscriptionMesh != null)
                Destroy(slot.InscriptionMesh);
            slot.InscriptionMesh = null;
            slot.InscriptionRenderer = null;
            slot.NameMesh = null;
            slot.DateMesh = null;
            slot.NameRenderer = null;
            slot.DateRenderer = null;
            if (slot.PortraitMaterial != null)
                Destroy(slot.PortraitMaterial);
            if (slot.Portrait != null)
                Destroy(slot.Portrait);
            slot.Root = null;
            slot.PortraitMaterial = null;
            slot.Portrait = null;
            slot.Id = slot.Name = slot.Date = slot.Inscription = slot.PortraitData = null;
        }

        internal void ClearSlots()
        {
            foreach (Slot slot in slots)
                Clear(slot);
        }

        public void Dispose()
        {
            if (fontSubscribed)
            {
                Font.textureRebuilt -= OnFontTextureRebuilt;
                fontSubscribed = false;
            }
            ClearSlots();
            if (letteringMaterial != null)
                Destroy(letteringMaterial);
            if (whiteLetteringAtlas != null)
                Destroy(whiteLetteringAtlas);
            if (classicMaterial != null)
                Destroy(classicMaterial);
            if (alternateMaterial != null)
                Destroy(alternateMaterial);
            if (classic != null)
                Destroy(classic);
            if (alternate != null)
                Destroy(alternate);
            if (quad != null)
                Destroy(quad);
            // The built-in font and its material belong to Unity, not this part.
        }
    }
}

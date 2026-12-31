using System.Collections.Generic;
using Automica.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace Automica.View
{
    [DefaultExecutionOrder(100)] // chạy sau camera để không trễ một khung hình
    public class SimulationChamber : MonoBehaviour
    {
        const int Points = 8; // Gradient của Unity chỉ nhận tối đa 8 khóa

        [SerializeField] Vector3 baseSize = new Vector3(100f, 100f, 100f); // Å, mức 1x
        [SerializeField, Range(0.1f, 10f)] float scale = 1f;
        [SerializeField] Material lineMaterial;   // shader Sprites/Default
        [SerializeField] Camera view;

        [Header("Độ dày")]
        [SerializeField] float pixelWidth = 1.5f;
        [SerializeField] float minWidthRatio = 0.00002f; // theo MaxSide
        [SerializeField] float maxWidthRatio = 0.01f;

        [Header("Mờ dần, khoảng cách theo MaxSide")]
        [SerializeField] float fadeStart = 0.5f;
        [SerializeField] float fadeEnd = 4f;
        [SerializeField, Range(0f, 1f)] float farAlpha = 0.25f;

        [Header("Lưới trục")]
        [SerializeField, Min(8f)] float targetGridPixels = 60f;
        [SerializeField, Range(0.05f, 1f)] float gridOpacity = 0.28f;
        [SerializeField, Range(0.01f, 1f)] float gridFadeStart = 0.05f;
        [SerializeField, Min(0.02f)] float gridFadeEnd = 0.8f;
        [SerializeField, Range(8, 64)] int maxGridDivisionsPerHalf = 24;
        bool showXYGrid = false;
        bool showXZGrid = true;
        bool showYZGrid = false;

        readonly LineRenderer[] edges = new LineRenderer[12];
        readonly Keyframe[] widths = new Keyframe[Points];
        readonly GradientAlphaKey[] alphas = new GradientAlphaKey[Points];
        readonly GradientColorKey[] colors =
            { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) };
        readonly AnimationCurve curve = new AnimationCurve();
        readonly Gradient gradient = new Gradient();
        bool missingViewWarningShown;
        Mesh gridMesh;
        Material gridMaterial;
        Color[] gridColors;
        Vector3[] gridVertices;
        float lastGridSpacing = -1f;
        Vector3 lastGridSize;

        public Vector3 Size => baseSize * scale;
        public float MaxSide => Mathf.Max(Size.x, Size.y, Size.z);

       public bool IsScreenPointInsideBox(Vector2 screenPoint)
        {
            Camera camera = view != null ? view : Camera.main;
            if (camera == null) return false;

            var bounds = new Bounds(transform.position, Size);
            if (bounds.Contains(camera.transform.position)) return true;
            return bounds.IntersectRay(camera.ScreenPointToRay(screenPoint));
        }

        public void SetScale(float value)
        {
            scale = Mathf.Clamp(value, 0.1f, 10f);
        }

        public void SetGridPlanes(bool xy, bool xz, bool yz)
        {
            if (showXYGrid == xy && showXZGrid == xz && showYZGrid == yz) return;
            showXYGrid = xy;
            showXZGrid = xz;
            showYZGrid = yz;
            lastGridSpacing = -1f;
        }

        void Awake()
        {
            EnsureRuntimeReferences();
        }

        void Start()
        {
            EnsureRuntimeReferences();
            SetScale(scale);
        }

        bool EnsureRuntimeReferences()
        {
            if (view == null) view = Camera.main;
            if (view == null)
            {
                if (!missingViewWarningShown)
                {
                    Debug.LogWarning("SimulationChamber cần một Camera để vẽ simulation box.", this);
                    missingViewWarningShown = true;
                }
                return false;
            }

            bool allEdgesReady = true;
            for (int i = 0; i < edges.Length; i++)
            {
                if (edges[i] == null)
                {
                    allEdgesReady = false;
                    break;
                }
            }
            if (allEdgesReady) return true;

            for (int i = 0; i < 12; i++)
            {
                var go = transform.Find("Edge" + i);
                if (go == null)
                {
                    var edgeObject = new GameObject("Edge" + i);
                    edgeObject.transform.SetParent(transform, false);
                    go = edgeObject.transform;
                }

                var line = go.GetComponent<LineRenderer>();
                if (line == null) line = go.gameObject.AddComponent<LineRenderer>();
                line.useWorldSpace = true;
                line.positionCount = Points;
                line.alignment = LineAlignment.View;
                line.shadowCastingMode = ShadowCastingMode.Off;
                line.receiveShadows = false;
                line.sharedMaterial = lineMaterial;
                edges[i] = line;
            }
            EnsureGrid();
            return true;
        }

        void LateUpdate()
        {
            if (!EnsureRuntimeReferences()) return;

            foreach (var edge in edges)
                if (edge) edge.enabled = ParametersPanel.ShowChamberEdges;

            Vector3 h = Size * 0.5f;
            int e = 0;
            for (int axis = 0; axis < 3; axis++)
                for (int u = -1; u <= 1; u += 2)
                    for (int v = -1; v <= 1; v += 2)
                    {
                        int j = (axis + 1) % 3, k = (axis + 2) % 3;
                        Vector3 a = Vector3.zero;
                        a[axis] = -h[axis];
                        a[j] = u * h[j];
                        a[k] = v * h[k];
                        Vector3 b = a;
                        b[axis] = h[axis];
                        Draw(edges[e++], transform.position + a, transform.position + b);
                    }
            UpdateGrid();
        }

        void EnsureGrid()
        {
            if (gridMesh != null) return;

            var gridObject = new GameObject("AxisGrid");
            gridObject.transform.SetParent(transform, false);
            var filter = gridObject.AddComponent<MeshFilter>();
            var renderer = gridObject.AddComponent<MeshRenderer>();
            gridMesh = new Mesh { name = "Adaptive Axis Grid" };
            gridMesh.MarkDynamic();
            filter.sharedMesh = gridMesh;

            Shader shader = Shader.Find("Sprites/Default")
                         ?? Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
            {
                Debug.LogWarning("No unlit shader found for the chamber grid.", this);
                gridObject.SetActive(false);
                return;
            }

            gridMaterial = new Material(shader)
            {
                color = Color.white
            };
            renderer.sharedMaterial = gridMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        void UpdateGrid()
        {
            if (gridMesh == null || view == null) return;

            float depth = Mathf.Max(Vector3.Dot(transform.position - view.transform.position,
                view.transform.forward), view.nearClipPlane);
            float worldPerPixel = 2f * depth * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad)
                                / Mathf.Max(1, view.pixelHeight);
            float minSpacing = MaxSide * 2f / maxGridDivisionsPerHalf;
            float spacing = NiceSpacing(Mathf.Max(minSpacing, worldPerPixel * targetGridPixels * 1.5f));
            if (!Mathf.Approximately(spacing, lastGridSpacing) || lastGridSize != Size)
            {
                lastGridSpacing = spacing;
                lastGridSize = Size;
                BuildGrid(spacing);
            }
            UpdateGridColors();
        }

        void UpdateGridColors()
        {
            if (gridVertices == null || gridColors == null) return;
            float side = Mathf.Max(MaxSide, 0.001f);
            for (int i = 0; i < gridVertices.Length; i++)
            {
                Vector3 world = transform.TransformPoint(gridVertices[i]);
                float distance = Vector3.Distance(view.transform.position, world) / side;
                float fade = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(gridFadeStart,
                    Mathf.Max(gridFadeStart + 0.01f, gridFadeEnd), distance));
                // Native line primitives stay one pixel wide. Alpha softens their appearance.
                gridColors[i] = new Color(0.58f, 0.61f, 0.66f, gridOpacity * 0.6f * (1f - fade));
            }
            gridMesh.colors = gridColors;
        }

        static float NiceSpacing(float value)
        {
            float power = Mathf.Pow(10f, Mathf.Floor(Mathf.Log10(Mathf.Max(value, 0.0001f))));
            float normalized = value / power;
            float step = normalized <= 1f ? 1f : normalized <= 2f ? 2f : normalized <= 5f ? 5f : 10f;
            return step * power;
        }

        void BuildGrid(float spacing)
        {
            var vertices = new List<Vector3>();
            var indices = new List<int>();
            Vector3 half = Size * 0.5f;

            if (showXYGrid)
            {
                for (float x = -half.x; x <= half.x + spacing * 0.01f; x += spacing)
                    AddGridLine(vertices, indices, new Vector3(x, -half.y, 0f), new Vector3(x, half.y, 0f));
                for (float y = -half.y; y <= half.y + spacing * 0.01f; y += spacing)
                    AddGridLine(vertices, indices, new Vector3(-half.x, y, 0f), new Vector3(half.x, y, 0f));
            }

            if (showXZGrid)
            {
                for (float x = -half.x; x <= half.x + spacing * 0.01f; x += spacing)
                    AddGridLine(vertices, indices, new Vector3(x, 0f, -half.z), new Vector3(x, 0f, half.z));
                for (float z = -half.z; z <= half.z + spacing * 0.01f; z += spacing)
                    AddGridLine(vertices, indices, new Vector3(-half.x, 0f, z), new Vector3(half.x, 0f, z));
            }

            if (showYZGrid)
            {
                for (float y = -half.y; y <= half.y + spacing * 0.01f; y += spacing)
                    AddGridLine(vertices, indices, new Vector3(0f, y, -half.z), new Vector3(0f, y, half.z));
                for (float z = -half.z; z <= half.z + spacing * 0.01f; z += spacing)
                    AddGridLine(vertices, indices, new Vector3(0f, -half.y, z), new Vector3(0f, half.y, z));
            }

            gridMesh.Clear();
            gridMesh.SetVertices(vertices);
            gridMesh.SetIndices(indices, MeshTopology.Lines, 0);
            gridVertices = vertices.ToArray();
            gridColors = new Color[gridVertices.Length];
            gridMesh.RecalculateBounds();
        }

        static void AddGridLine(List<Vector3> vertices, List<int> indices, Vector3 a, Vector3 b)
        {
            const int segments = 24;
            for (int i = 0; i < segments; i++)
            {
                int start = vertices.Count;
                vertices.Add(Vector3.Lerp(a, b, i / (float)segments));
                vertices.Add(Vector3.Lerp(a, b, (i + 1f) / segments));
                indices.Add(start);
                indices.Add(start + 1);
            }
        }

        void Draw(LineRenderer line, Vector3 a, Vector3 b)
        {
            if (line == null || view == null) return;

            Transform cam = view.transform;
            float side = MaxSide;
            // chiều cao thế giới ứng với 1 pixel, tại độ sâu bằng 1
            float perPixel = 2f * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad) / view.pixelHeight;

            for (int i = 0; i < Points; i++)
            {
                float t = i / (Points - 1f);
                Vector3 p = Vector3.Lerp(a, b, t);
                line.SetPosition(i, p);

                float depth = Mathf.Max(Vector3.Dot(p - cam.position, cam.forward), view.nearClipPlane);
                float width = Mathf.Clamp(depth * perPixel * pixelWidth,
                                          side * minWidthRatio, side * maxWidthRatio);
                widths[i] = new Keyframe(t, width);

                float dist = Vector3.Distance(cam.position, p) / side;
                float fade = Mathf.InverseLerp(fadeStart, fadeEnd, dist);
                alphas[i] = new GradientAlphaKey(Mathf.Lerp(1f, farAlpha, fade), t);
            }

            // tiếp tuyến tuyến tính giữa các khóa
            for (int i = 0; i < Points - 1; i++)
            {
                float slope = (widths[i + 1].value - widths[i].value) * (Points - 1);
                widths[i].outTangent = slope;
                widths[i + 1].inTangent = slope;
            }

            curve.keys = widths;
            line.widthCurve = curve;
            gradient.SetKeys(colors, alphas);
            line.colorGradient = gradient;
        }

        void OnDestroy()
        {
            if (gridMesh != null) Destroy(gridMesh);
            if (gridMaterial != null) Destroy(gridMaterial);
        }
    }
}

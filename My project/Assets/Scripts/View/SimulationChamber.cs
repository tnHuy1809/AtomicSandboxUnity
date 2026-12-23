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
        [SerializeField, Range(1, 10)] int scale = 1;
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

        readonly LineRenderer[] edges = new LineRenderer[12];
        readonly Keyframe[] widths = new Keyframe[Points];
        readonly GradientAlphaKey[] alphas = new GradientAlphaKey[Points];
        readonly GradientColorKey[] colors =
            { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) };
        readonly AnimationCurve curve = new AnimationCurve();
        readonly Gradient gradient = new Gradient();
        bool missingViewWarningShown;

        public Vector3 Size => baseSize * scale;
        public float MaxSide => Mathf.Max(Size.x, Size.y, Size.z);

        public bool IsScreenPointInsideBox(Vector2 screenPoint)
        {
            Camera camera = view != null ? view : Camera.main;
            if (camera == null) return false;

            Vector3 half = Size * 0.5f;
            float minX = float.PositiveInfinity;
            float maxX = float.NegativeInfinity;
            float minY = float.PositiveInfinity;
            float maxY = float.NegativeInfinity;
            bool hasVisibleCorner = false;

            for (int x = -1; x <= 1; x += 2)
                for (int y = -1; y <= 1; y += 2)
                    for (int z = -1; z <= 1; z += 2)
                    {
                        Vector3 worldCorner = transform.position + Vector3.Scale(
                            half, new Vector3(x, y, z));
                        Vector3 screenCorner = camera.WorldToScreenPoint(worldCorner);
                        if (screenCorner.z <= 0f) continue;

                        hasVisibleCorner = true;
                        minX = Mathf.Min(minX, screenCorner.x);
                        maxX = Mathf.Max(maxX, screenCorner.x);
                        minY = Mathf.Min(minY, screenCorner.y);
                        maxY = Mathf.Max(maxY, screenCorner.y);
                    }

            return hasVisibleCorner
                && screenPoint.x >= minX && screenPoint.x <= maxX
                && screenPoint.y >= minY && screenPoint.y <= maxY;
        }

        public void SetScale(int value)
        {
            scale = value;
            Debug.Log("Cạnh khối: " + UnitFormatter.Length(MaxSide));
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
            return true;
        }

        void LateUpdate()
        {
            if (!EnsureRuntimeReferences()) return;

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
    }
}

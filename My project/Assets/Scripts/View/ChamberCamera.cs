using UnityEngine;
using UnityEngine.InputSystem;

namespace Automica.View
{
    public class ChamberCamera : MonoBehaviour
    {
        [SerializeField] SimulationChamber chamber;
        [SerializeField] float lookSpeed = 0.15f;
        [SerializeField] float moveSpeed = 0.5f;        // phần cạnh khối mỗi giây
        [SerializeField] float zoomStep = 0.08f;        // phần cạnh khối mỗi nấc cuộn
        [SerializeField] float maxDistanceRatio = 3f;   // giới hạn xa tính từ tâm
        [SerializeField] float focusDistance = 5f;      // Å, khoảng cách khi mới focus
        [SerializeField] float focusSmoothTime = 0.25f; // giây

        float yaw, pitch;
        Vector3 offset, offsetVelocity;

        public void FocusOn(Transform target)
        {
            Target = target;
            distance = Vector3.Distance(transform.position, target.position);
            offset = transform.position + transform.forward * distance - target.position;
            wantedDistance = focusDistance;
            offsetVelocity = Vector3.zero;
            distanceVelocity = 0f;
        }
        float distance, wantedDistance, distanceVelocity;
        bool orbiting;

        /// Hạt đang được khóa làm tâm xoay, null = bay tự do.
        public Transform Target { get; private set; }


        public void Unfocus() => Target = null;

        void Orbit(Mouse mouse, Keyboard keys)
        {
            bool leave = keys.escapeKey.isPressed || keys.wKey.isPressed || keys.aKey.isPressed
                || keys.sKey.isPressed || keys.dKey.isPressed || keys.spaceKey.isPressed
                || keys.xKey.isPressed || keys.eKey.isPressed || keys.qKey.isPressed;
            if (leave) { Unfocus(); return; }

            Vector2 pointer = mouse.position.ReadValue();
            bool overUI = IsOverUI(pointer);
            bool insideBox = chamber.IsScreenPointInsideBox(pointer);
            if (!overUI && insideBox)
            {
                if (orbiting)
                {
                    Vector2 d = mouse.delta.ReadValue();
                    yaw += d.x * lookSpeed;
                    pitch = Mathf.Clamp(pitch - d.y * lookSpeed, -89f, 89f);
                }
                if (!orbiting)
                {
                    float scroll = mouse.scroll.ReadValue().y;
                    if (scroll != 0f)
                        wantedDistance = Mathf.Clamp(
                            wantedDistance * (scroll > 0f ? 0.85f : 1.18f), 0.5f, 50f);
                }
            }

            offset = Vector3.SmoothDamp(offset, Vector3.zero, ref offsetVelocity, focusSmoothTime);
            Vector3 pivot = Target.position + offset;
            distance = Mathf.SmoothDamp(distance, wantedDistance, ref distanceVelocity, focusSmoothTime);
            var rot = Quaternion.Euler(pitch, yaw, 0f);
            transform.SetPositionAndRotation(pivot - rot * Vector3.forward * distance, rot);
        }

        void Start()
        {
            transform.position = chamber.transform.position
                + new Vector3(0f, 0f, -chamber.MaxSide * 2f);
            transform.rotation = Quaternion.identity;
        }

        void LateUpdate()
        {
            var mouse = Mouse.current;
            var keys = Keyboard.current;
            if (mouse == null || keys == null) return;

            if (keys.enterKey.wasPressedThisFrame || keys.escapeKey.wasPressedThisFrame)
                BlurUIFocus();

            Vector2 pointer = mouse.position.ReadValue();
            if ((mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame)
            && !IsOverUI(pointer))
            BlurUIFocus();
            UpdateOrbitState(mouse, pointer);

            // Đang khóa vào hạt (hạt bị xóa thì tự thoát)
            if (Target != null)
            {
                Orbit(mouse, keys);
                return;
            }

            bool overUI = IsOverUI(pointer);
            bool insideBox = chamber.IsScreenPointInsideBox(pointer);
            if (!orbiting && (overUI || ParametersPanel.Typing || !insideBox))
                return;

            if (orbiting)
            {
                Vector2 d = mouse.delta.ReadValue();
                yaw += d.x * lookSpeed;
                pitch = Mathf.Clamp(pitch - d.y * lookSpeed, -89f, 89f);
            }

            // Khi đang kéo view, không xử lý zoom/di chuyển nếu con trỏ đã
            // đi qua panel hoặc ra ngoài simulation box.
            if (orbiting && (overUI || !insideBox)) return;
            var rot = Quaternion.Euler(pitch, yaw, 0f);

            float side = chamber.MaxSide;
            var input = new Vector3(
                Axis(keys.dKey.isPressed, keys.aKey.isPressed),
                0f,
                Axis(keys.wKey.isPressed, keys.sKey.isPressed));
            float boost = keys.leftShiftKey.isPressed ? 3f : 1f;
            Vector3 move = rot * input.normalized * (side * moveSpeed * boost * Time.deltaTime);

            // Space bay lên, X bay xuống theo trục đứng của thế giới (E/Q vẫn dùng được)
            float vertical = Axis(keys.spaceKey.isPressed || keys.eKey.isPressed,
                                  keys.xKey.isPressed || keys.qKey.isPressed);
            move += Vector3.up * (vertical * side * moveSpeed * boost * Time.deltaTime);

            float scroll = mouse.scroll.ReadValue().y;
            if (scroll != 0)
                move += rot * Vector3.forward * (Mathf.Sign(scroll) * side * zoomStep);

            // Không cho đi quá xa khối
            Vector3 center = chamber.transform.position;
            Vector3 offset = transform.position + move - center;
            offset = Vector3.ClampMagnitude(offset, side * maxDistanceRatio);
            Vector3 position = center + offset;

            transform.SetPositionAndRotation(position, rot);
        }

        static float Axis(bool positive, bool negative) =>
            (positive ? 1f : 0f) - (negative ? 1f : 0f);

        void UpdateOrbitState(Mouse mouse, Vector2 pointer)
        {
            if (mouse.rightButton.wasPressedThisFrame)
            {
                bool overUI = IsOverUI(pointer);
                bool insideBox = chamber.IsScreenPointInsideBox(pointer);
                orbiting = !overUI && insideBox;
                if (orbiting) BlurUIFocus();
            }

            if (!mouse.rightButton.isPressed)
                orbiting = false;
        }

        static bool IsOverUI(Vector2 screenPosition) =>
            ParametersPanel.PointerOver
            || CreativeBar.PointerOver || ParticleInspector.PointerOver
            || ParametersPanel.IsPointerOverUI(screenPosition)
            || CreativeBar.IsPointerOverUI(screenPosition);

        static void BlurUIFocus()
        {
            ParametersPanel.BlurFocusedInput();
            CreativeBar.BlurFocusedInput();
        }
    }
}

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

        float yaw, pitch;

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

            if (mouse.rightButton.isPressed)
            {
                Vector2 d = mouse.delta.ReadValue();
                yaw += d.x * lookSpeed;
                pitch = Mathf.Clamp(pitch - d.y * lookSpeed, -89f, 89f);
            }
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
    }
}

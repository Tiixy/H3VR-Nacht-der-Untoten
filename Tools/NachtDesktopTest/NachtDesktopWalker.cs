using UnityEngine;

// No UnityEditor references here. Compatible with Unity 5.6.
namespace Ticksy.NachtTesting
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class NachtDesktopWalker : MonoBehaviour
    {
        private CharacterController body;
        private Camera view;
        private Vector3 start;
        private float pitch;
        private float verticalSpeed;
        private bool captured;
        private int environmentLayer;
        private bool ignoredEnvironment;

        private void Awake()
        {
            body = GetComponent<CharacterController>();
            body.height = 1.8f;
            body.radius = 0.3f;
            body.center = new Vector3(0f, 0.9f, 0f);
            body.stepOffset = 0.25f;
            body.slopeLimit = 45f;
            body.skinWidth = 0.04f;
            body.minMoveDistance = 0f;
            start = transform.position;
            GameObject cameraObject = new GameObject("Desktop test camera");
            cameraObject.transform.SetParent(transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            view = cameraObject.AddComponent<Camera>();
            view.nearClipPlane = 0.05f;
            view.farClipPlane = 500f;
            view.fieldOfView = 75f;
            view.stereoTargetEye = UnityEngine.StereoTargetEyeMask.None;
            cameraObject.AddComponent<AudioListener>();
            // This is a generic Unity collision test, not H3VR's player controller.
            environmentLayer = LayerMask.NameToLayer("Environment");
            if (environmentLayer >= 0)
            {
                ignoredEnvironment = Physics.GetIgnoreLayerCollision(gameObject.layer, environmentLayer);
                Physics.IgnoreLayerCollision(gameObject.layer, environmentLayer, false);
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                SetCapture(false);
            if (Input.GetMouseButtonDown(0) && !captured)
                SetCapture(true);
            if (Input.GetKeyDown(KeyCode.R) || transform.position.y < -20f)
                ResetPosition();

            bool focused = captured && Application.isFocused;
            if (focused)
            {
                transform.Rotate(0f, Input.GetAxis("Mouse X") * 2f, 0f);
                pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * 2f, -85f, 85f);
                view.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }

            float horizontal = 0f;
            float forward = 0f;
            if (focused)
            {
                if (Input.GetKey(KeyCode.A)) horizontal -= 1f;
                if (Input.GetKey(KeyCode.D)) horizontal += 1f;
                if (Input.GetKey(KeyCode.S)) forward -= 1f;
                if (Input.GetKey(KeyCode.W)) forward += 1f;
            }
            Vector3 wish = Vector3.ClampMagnitude(transform.right * horizontal + transform.forward * forward, 1f);
            float speed = focused && Input.GetKey(KeyCode.LeftShift) ? 5f : 2.5f;
            if (body.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;
            if (focused && body.isGrounded && Input.GetKeyDown(KeyCode.Space))
                verticalSpeed = Mathf.Sqrt(2f * 9.81f * 0.7f);
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            verticalSpeed -= 9.81f * dt;
            body.Move((wish * speed + Vector3.up * verticalSpeed) * dt);
            if (focused && Input.GetKeyDown(KeyCode.F)) DropBall();
        }

        private void ResetPosition()
        {
            body.enabled = false;
            transform.position = start;
            verticalSpeed = 0f;
            body.enabled = true;
        }

        private void DropBall()
        {
            GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = "Temporary collision test ball";
            ball.transform.position = view.transform.position + view.transform.forward * 0.7f;
            ball.transform.localScale = Vector3.one * 0.15f;
            ball.AddComponent<Rigidbody>().mass = 0.2f;
            Destroy(ball, 15f);
        }

        private void SetCapture(bool value)
        {
            captured = value;
            Cursor.lockState = value ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !value;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) SetCapture(false);
        }

        private void OnDestroy()
        {
            SetCapture(false);
            if (environmentLayer >= 0)
                Physics.IgnoreLayerCollision(gameObject.layer, environmentLayer, ignoredEnvironment);
        }

        private void OnGUI()
        {
            GUI.Box(new Rect(12, 12, 450, 95),
                "NACHT DESKTOP TEST\n" +
                "Click game view: mouse look | Esc: release mouse\n" +
                "WASD: walk | Shift: run | Space: jump | R: reset\n" +
                "F: drop test ball | Stop Play to return to your map");
        }
    }
}

using UnityEngine;

namespace Platformer2D
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteMotionAnimator2D : MonoBehaviour
    {
        public enum MotionPreset
        {
            Player,
            Enemy
        }

        [SerializeField] private MotionPreset preset = MotionPreset.Player;
        [SerializeField] private Rigidbody2D body;

        [Header("Idle")]
        [SerializeField] private float idleBobAmplitude = 0.03f;
        [SerializeField] private float idleBobSpeed = 2.2f;

        [Header("Run")]
        [SerializeField] private float runBobAmplitude = 0.08f;
        [SerializeField] private float runBobSpeed = 10f;
        [SerializeField] private float runStretch = 0.05f;

        [Header("Air")]
        [SerializeField] private float airStretchX = 0.06f;
        [SerializeField] private float airStretchY = -0.08f;

        private Vector3 baseScaleAbs;
        private Vector3 baseLocalPosition;
        private float phase;

        private void Awake()
        {
            if (body == null)
            {
                body = GetComponent<Rigidbody2D>();
            }

            Vector3 localScale = transform.localScale;
            baseScaleAbs = new Vector3(Mathf.Abs(localScale.x), Mathf.Abs(localScale.y), Mathf.Abs(localScale.z));
            baseLocalPosition = transform.localPosition;
            phase = Random.value * 100f;

            if (preset == MotionPreset.Enemy)
            {
                idleBobAmplitude = 0.02f;
                idleBobSpeed = 2.8f;
                runBobAmplitude = 0.04f;
                runBobSpeed = 7f;
                runStretch = 0.03f;
                airStretchX = 0.02f;
                airStretchY = -0.03f;
            }
        }

        public void SetPreset(MotionPreset motionPreset)
        {
            preset = motionPreset;
        }

        private void Update()
        {
            float horizontalSpeed = body != null ? Mathf.Abs(body.velocity.x) : 0f;
            float verticalSpeed = body != null ? body.velocity.y : 0f;

            bool isRunning = horizontalSpeed > 0.2f;
            bool isAirborne = Mathf.Abs(verticalSpeed) > 0.15f;

            float bobSpeed = isRunning ? runBobSpeed : idleBobSpeed;
            float bobAmplitude = isRunning ? runBobAmplitude : idleBobAmplitude;
            float bob = Mathf.Sin((Time.time + phase) * bobSpeed) * bobAmplitude;

            Vector3 localPosition = baseLocalPosition;
            localPosition.y += bob;
            transform.localPosition = localPosition;

            float xStretch = isRunning ? runStretch : 0f;
            float yStretch = isRunning ? -runStretch : 0f;

            if (isAirborne)
            {
                xStretch += airStretchX;
                yStretch += airStretchY;
            }

            float currentSign = Mathf.Sign(transform.localScale.x);
            if (Mathf.Approximately(currentSign, 0f))
            {
                currentSign = 1f;
            }

            transform.localScale = new Vector3(
                currentSign * baseScaleAbs.x * (1f + xStretch),
                baseScaleAbs.y * (1f + yStretch),
                baseScaleAbs.z);
        }
    }
}

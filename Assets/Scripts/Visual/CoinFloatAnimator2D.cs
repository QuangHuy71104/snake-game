using UnityEngine;

namespace Platformer2D
{
    public class CoinFloatAnimator2D : MonoBehaviour
    {
        [SerializeField] private float floatAmplitude = 0.12f;
        [SerializeField] private float floatSpeed = 2.5f;
        [SerializeField] private float spinSpeed = 8f;

        private Vector3 startLocalPosition;
        private Vector3 startScale;
        private float phase;

        private void Awake()
        {
            startLocalPosition = transform.localPosition;
            startScale = transform.localScale;
            phase = Random.value * 10f;
        }

        private void Update()
        {
            float t = Time.time + phase;
            float bob = Mathf.Sin(t * floatSpeed) * floatAmplitude;
            transform.localPosition = startLocalPosition + new Vector3(0f, bob, 0f);

            float spin = Mathf.Abs(Mathf.Cos(t * spinSpeed));
            float xScale = Mathf.Lerp(0.25f, 1f, spin);
            transform.localScale = new Vector3(startScale.x * xScale, startScale.y, startScale.z);
        }
    }
}

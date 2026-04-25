using UnityEngine;

namespace Platformer2D
{
    [RequireComponent(typeof(Collider2D))]
    public class MovingPlatform2D : MonoBehaviour
    {
        [SerializeField] private Transform pointA;
        [SerializeField] private Transform pointB;
        [SerializeField] private float speed = 2f;
        [SerializeField] private float pauseDuration = 0.2f;

        private Transform targetPoint;
        private float pauseTimer;

        public void ConfigurePath(Transform pathPointA, Transform pathPointB, float moveSpeed, float waitDuration)
        {
            pointA = pathPointA;
            pointB = pathPointB;
            speed = moveSpeed;
            pauseDuration = waitDuration;
            targetPoint = pointB != null ? pointB : pointA;
        }

        private void Start()
        {
            targetPoint = pointB;
        }

        private void Update()
        {
            if (pointA == null || pointB == null)
            {
                return;
            }

            if (pauseTimer > 0f)
            {
                pauseTimer -= Time.deltaTime;
                return;
            }

            transform.position = Vector3.MoveTowards(transform.position, targetPoint.position, speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPoint.position) <= 0.01f)
            {
                targetPoint = targetPoint == pointA ? pointB : pointA;
                pauseTimer = pauseDuration;
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!collision.collider.TryGetComponent<PlayerController2D>(out _))
            {
                return;
            }

            if (!IsPlayerStandingOnTop(collision))
            {
                return;
            }

            collision.collider.transform.SetParent(transform);
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (!collision.collider.TryGetComponent<PlayerController2D>(out _))
            {
                return;
            }

            if (collision.collider.transform.parent == transform)
            {
                collision.collider.transform.SetParent(null);
            }
        }

        private static bool IsPlayerStandingOnTop(Collision2D collision)
        {
            for (int i = 0; i < collision.contactCount; i++)
            {
                if (collision.GetContact(i).normal.y < -0.5f)
                {
                    return true;
                }
            }

            return false;
        }

        private void OnDrawGizmosSelected()
        {
            if (pointA == null || pointB == null)
            {
                return;
            }

            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(pointA.position, pointB.position);
            Gizmos.DrawWireSphere(pointA.position, 0.08f);
            Gizmos.DrawWireSphere(pointB.position, 0.08f);
        }
    }
}

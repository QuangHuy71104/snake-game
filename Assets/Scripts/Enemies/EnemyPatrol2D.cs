using System.Collections;
using UnityEngine;

namespace Platformer2D
{
    [RequireComponent(typeof(Collider2D))]
    public class EnemyPatrol2D : MonoBehaviour
    {
        [Header("Path")]
        [SerializeField] private Transform pointA;
        [SerializeField] private Transform pointB;
        [SerializeField] private float speed = 2f;
        [SerializeField] private float waitAtPoint = 0.2f;

        [Header("Combat")]
        [SerializeField] private bool canBeStomped = true;
        [SerializeField] private float stompBounceForce = 10f;
        [SerializeField] private float stompTolerance = 0.2f;
        [SerializeField] private GameObject visualRoot;

        private Transform targetPoint;
        private bool waiting;
        private bool defeated;

        public void ConfigurePatrol(Transform patrolPointA, Transform patrolPointB, float moveSpeed, float waitDuration)
        {
            pointA = patrolPointA;
            pointB = patrolPointB;
            speed = moveSpeed;
            waitAtPoint = waitDuration;
            targetPoint = pointB != null ? pointB : pointA;
        }

        public void SetVisualRoot(GameObject root)
        {
            if (root != null)
            {
                visualRoot = root;
            }
        }

        private void Start()
        {
            targetPoint = pointB;

            if (visualRoot == null)
            {
                visualRoot = gameObject;
            }
        }

        private void Update()
        {
            if (defeated || waiting || pointA == null || pointB == null)
            {
                return;
            }

            transform.position = Vector3.MoveTowards(transform.position, targetPoint.position, speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, targetPoint.position) <= 0.02f)
            {
                StartCoroutine(WaitAndSwapTarget());
            }
        }

        private IEnumerator WaitAndSwapTarget()
        {
            waiting = true;
            yield return new WaitForSeconds(waitAtPoint);
            targetPoint = targetPoint == pointA ? pointB : pointA;
            waiting = false;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (defeated)
            {
                return;
            }

            if (!collision.collider.TryGetComponent<PlayerLife>(out var playerLife))
            {
                return;
            }

            if (playerLife.IsInvulnerable)
            {
                return;
            }

            bool stomped = false;
            Rigidbody2D playerBody = collision.collider.attachedRigidbody;

            if (canBeStomped && playerBody != null)
            {
                for (int i = 0; i < collision.contactCount; i++)
                {
                    ContactPoint2D contact = collision.GetContact(i);
                    if (contact.normal.y < -0.5f && playerBody.velocity.y <= -stompTolerance)
                    {
                        stomped = true;
                        break;
                    }
                }
            }

            if (stomped)
            {
                if (collision.collider.TryGetComponent<PlayerController2D>(out var controller))
                {
                    controller.Bounce(stompBounceForce);
                }

                Defeat();
                return;
            }

            playerLife.TakeHit();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (defeated)
            {
                return;
            }

            if (!other.TryGetComponent<PlayerLife>(out var playerLife))
            {
                return;
            }

            playerLife.TakeHit();
        }

        private void Defeat()
        {
            defeated = true;

            if (visualRoot != null)
            {
                visualRoot.SetActive(false);
            }

            Destroy(gameObject, 0.05f);
        }

        private void OnDrawGizmosSelected()
        {
            if (pointA == null || pointB == null)
            {
                return;
            }

            Gizmos.color = Color.red;
            Gizmos.DrawLine(pointA.position, pointB.position);
            Gizmos.DrawWireSphere(pointA.position, 0.1f);
            Gizmos.DrawWireSphere(pointB.position, 0.1f);
        }
    }
}

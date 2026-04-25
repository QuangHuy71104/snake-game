using UnityEngine;

namespace Platformer2D
{
    public class DamageZone : MonoBehaviour
    {
        [SerializeField] private bool destroyAfterHit;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent<PlayerLife>(out var playerLife))
            {
                return;
            }

            playerLife.TakeHit();

            if (destroyAfterHit)
            {
                Destroy(gameObject);
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!collision.collider.TryGetComponent<PlayerLife>(out var playerLife))
            {
                return;
            }

            playerLife.TakeHit();

            if (destroyAfterHit)
            {
                Destroy(gameObject);
            }
        }
    }
}

using UnityEngine;

namespace Platformer2D
{
    public class CoinCollectible : MonoBehaviour
    {
        [SerializeField] private int value = 1;
        [SerializeField] private AudioClip collectClip;
        [SerializeField] private float destroyDelay;

        private bool collected;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (collected)
            {
                return;
            }

            if (!other.TryGetComponent<PlayerController2D>(out _))
            {
                return;
            }

            collected = true;
            GameManager.Instance?.AddCoins(value);

            if (collectClip != null)
            {
                AudioSource.PlayClipAtPoint(collectClip, transform.position);
            }

            if (destroyDelay <= 0f)
            {
                Destroy(gameObject);
            }
            else
            {
                Destroy(gameObject, destroyDelay);
            }
        }
    }
}

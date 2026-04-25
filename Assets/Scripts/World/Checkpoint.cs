using UnityEngine;

namespace Platformer2D
{
    public class Checkpoint : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer indicator;
        [SerializeField] private Color inactiveColor = Color.gray;
        [SerializeField] private Color activeColor = Color.green;

        private bool activated;

        private void Awake()
        {
            if (indicator == null)
            {
                indicator = GetComponentInChildren<SpriteRenderer>();
            }

            SetVisual(false);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (activated)
            {
                return;
            }

            if (!other.TryGetComponent<PlayerLife>(out var playerLife))
            {
                return;
            }

            playerLife.SetCheckpoint(transform);
            activated = true;
            SetVisual(true);
        }

        private void SetVisual(bool active)
        {
            if (indicator == null)
            {
                return;
            }

            indicator.color = active ? activeColor : inactiveColor;
        }
    }
}

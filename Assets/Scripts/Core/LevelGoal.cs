using UnityEngine;

namespace Platformer2D
{
    public class LevelGoal : MonoBehaviour
    {
        [SerializeField] private bool requireAllCoins;

        public void SetRequireAllCoins(bool required)
        {
            requireAllCoins = required;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent<PlayerController2D>(out _))
            {
                return;
            }

            GameManager manager = GameManager.Instance;
            if (manager == null)
            {
                return;
            }

            if (requireAllCoins && manager.CollectedCoins < manager.TotalCoins)
            {
                return;
            }

            manager.CompleteLevel();
        }
    }
}

using System;
using System.Collections;
using UnityEngine;

namespace Platformer2D
{
    [RequireComponent(typeof(PlayerController2D))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerLife : MonoBehaviour
    {
        [SerializeField] private int maxLives = 3;
        [SerializeField] private float respawnDelay = 0.6f;
        [SerializeField] private float invulnerabilityDuration = 1f;
        [SerializeField] private float blinkInterval = 0.08f;
        [SerializeField] private SpriteRenderer spriteRenderer;

        private PlayerController2D controller;
        private Rigidbody2D body;
        private Vector3 spawnPoint;
        private bool isRespawning;
        private bool isInvulnerable;

        public event Action<int, int> LivesChanged;

        public int CurrentLives { get; private set; }
        public int MaxLives => maxLives;
        public bool IsInvulnerable => isInvulnerable;

        private void Awake()
        {
            controller = GetComponent<PlayerController2D>();
            body = GetComponent<Rigidbody2D>();

            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            }
        }

        private void Start()
        {
            spawnPoint = transform.position;
            CurrentLives = maxLives;
            LivesChanged?.Invoke(CurrentLives, maxLives);
        }

        public void SetCheckpoint(Transform checkpoint)
        {
            if (checkpoint == null)
            {
                return;
            }

            spawnPoint = checkpoint.position;
        }

        public void TakeHit()
        {
            if (CurrentLives <= 0 || isRespawning || isInvulnerable)
            {
                return;
            }

            CurrentLives -= 1;
            LivesChanged?.Invoke(CurrentLives, maxLives);

            if (CurrentLives <= 0)
            {
                controller.SetControlEnabled(false);
                body.velocity = Vector2.zero;

                if (spriteRenderer != null)
                {
                    spriteRenderer.enabled = true;
                }

                GameManager.Instance?.NotifyGameOver();
                return;
            }

            StartCoroutine(RespawnRoutine());
        }

        public void AddLives(int amount)
        {
            if (amount <= 0 || CurrentLives <= 0)
            {
                return;
            }

            CurrentLives = Mathf.Min(maxLives, CurrentLives + amount);
            LivesChanged?.Invoke(CurrentLives, maxLives);
        }

        private IEnumerator RespawnRoutine()
        {
            isRespawning = true;
            controller.SetControlEnabled(false);
            body.velocity = Vector2.zero;
            transform.position = spawnPoint;

            yield return new WaitForSeconds(respawnDelay);

            controller.SetControlEnabled(true);
            isRespawning = false;

            yield return StartCoroutine(InvulnerabilityRoutine());
        }

        private IEnumerator InvulnerabilityRoutine()
        {
            isInvulnerable = true;

            float interval = Mathf.Max(0.03f, blinkInterval);
            float elapsed = 0f;

            while (elapsed < invulnerabilityDuration)
            {
                elapsed += interval;

                if (spriteRenderer != null)
                {
                    spriteRenderer.enabled = !spriteRenderer.enabled;
                }

                yield return new WaitForSeconds(interval);
            }

            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = true;
            }

            isInvulnerable = false;
        }
    }
}

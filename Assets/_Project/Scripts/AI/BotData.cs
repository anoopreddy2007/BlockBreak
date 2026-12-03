using UnityEngine;

namespace Blockbreak.AI
{
    public enum BotArchetype
    {
        Grunt,
        Rusher,
        Sniper
    }

    /// <summary>
    /// Data-driven configuration for Grunt, Rusher, and Sniper bots (PRD F4).
    /// </summary>
    [CreateAssetMenu(fileName = "NewBotData", menuName = "Blockbreak/Bot Data")]
    public class BotData : ScriptableObject
    {
        [Header("Identity")]
        public string botName = "Grunt";
        public BotArchetype archetype = BotArchetype.Grunt;
        public int scoreValue = 100;

        [Header("Navigation & Detection")]
        public float moveSpeed = 5.5f;
        public float detectionRange = 35f;
        public float preferredAttackRange = 16f;
        public float stopDistance = 8f;
        public float pathUpdateInterval = 0.2f;

        [Header("Combat & Fairness")]
        public float damage = 12f;
        public float attackCooldown = 0.9f;
        [Tooltip("Delay after spotting the player before the first shot/dash.")]
        public float reactionDelay = 0.35f;
        [Tooltip("Half-angle spread in degrees for ranged bots so they feel fair.")]
        public float inaccuracyDegrees = 4.5f;
        public float projectileRange = 60f;

        [Header("Rusher Dash")]
        public float dashSpeed = 16f;
        public float dashDuration = 0.35f;
        public float meleeRange = 2.2f;

        [Header("Feedback")]
        public GameObject tracerPrefab;
        public AudioClip attackClip;
        public AudioClip deathClip;
    }
}

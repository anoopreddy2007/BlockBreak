using UnityEngine;

namespace Blockbreak.Weapons
{
    public enum FireMode
    {
        Auto,
        Semi
    }

    /// <summary>
    /// Data-driven weapon definition (SMG/Pistol, Shotgun, Sniper) per PRD F2.
    /// </summary>
    [CreateAssetMenu(fileName = "NewWeaponData", menuName = "Blockbreak/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        [Header("Identity")]
        public string weaponName = "SMG";
        public FireMode fireMode = FireMode.Auto;

        [Header("Damage & Ballistics (Hitscan)")]
        public float damage = 22f;
        public float headshotMultiplier = 2.0f;
        public float range = 120f;
        [Min(1)] public int pelletsPerShot = 1;

        [Header("Fire Rate & Ammo")]
        [Tooltip("Rounds per minute.")]
        public float fireRateRPM = 650f;
        public int magazineSize = 30;
        public int startingReserveAmmo = 150;
        public float reloadTime = 1.4f;

        [Header("Spread & Recoil")]
        [Tooltip("Spread cone half-angle in degrees when firing from hip.")]
        public float hipfireSpreadDegrees = 1.6f;
        [Tooltip("Spread cone half-angle in degrees when aiming/scoping.")]
        public float scopedSpreadDegrees = 0.25f;
        public float recoilPitch = 1.1f;
        public float recoilYawRandom = 0.45f;

        [Header("Aim / Scope")]
        public bool supportsScope = true;
        public float scopedFov = 55f;

        [Header("Feedback & Audio")]
        public GameObject tracerPrefab;
        public GameObject hitSparkPrefab;
        public GameObject impactDecalPrefab;
        public AudioClip fireClip;
        public AudioClip reloadClip;
        public AudioClip dryFireClip;

        public float SecondsBetweenShots => 60f / Mathf.Max(1f, fireRateRPM);
    }
}

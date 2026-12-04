using System.Collections;
using UnityEngine;
using Blockbreak.Player;
using Blockbreak.Weapons;

namespace Blockbreak.Rooms
{
    public enum PickupType
    {
        Health,
        Ammo,
        SpeedBoost
    }

    /// <summary>
    /// Collectible health, ammo, or temporary speed-boost pickup (PRD Core Loop & Stretch).
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class Pickup : MonoBehaviour
    {
        [SerializeField] private PickupType pickupType = PickupType.Health;
        [SerializeField] private float amount = 25f;
        [SerializeField] private float speedBoostDuration = 5f;
        [SerializeField] private float bobAmplitude = 0.12f;
        [SerializeField] private float bobSpeed = 3f;
        [SerializeField] private float rotateSpeed = 90f;
        [SerializeField] private AudioClip pickupClip;

        private Vector3 _startPos;
        private bool _consumed;

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void Start()
        {
            _startPos = transform.position;
        }

        private void Update()
        {
            float yOffset = Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
            transform.position = _startPos + Vector3.up * yOffset;
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_consumed || !other.CompareTag("Player"))
            {
                return;
            }

            bool applied = false;

            switch (pickupType)
            {
                case PickupType.Health:
                    if (other.TryGetComponent<PlayerHealth>(out var health) && health.CurrentHealth < health.MaxHealth)
                    {
                        health.Heal(amount);
                        applied = true;
                    }
                    break;

                case PickupType.Ammo:
                    WeaponHolder holder = other.GetComponentInChildren<WeaponHolder>();
                    if (holder != null && holder.CurrentWeapon != null)
                    {
                        holder.CurrentWeapon.AddAmmo(Mathf.RoundToInt(amount));
                        applied = true;
                    }
                    break;

                case PickupType.SpeedBoost:
                    if (other.TryGetComponent<PlayerMovement>(out var movement))
                    {
                        applied = true;
                        movement.StartCoroutine(ApplySpeedBoostCoroutine(movement));
                    }
                    break;
            }

            if (!applied)
            {
                return;
            }

            _consumed = true;
            if (pickupClip != null)
            {
                Core.AudioManager.Instance?.PlaySfx(pickupClip);
            }
            Destroy(gameObject);
        }

        private IEnumerator ApplySpeedBoostCoroutine(PlayerMovement movement)
        {
            Vector3 forwardBoost = movement.transform.forward * amount;
            movement.AddImpulse(forwardBoost, resetVerticalVelocity: false);
            yield return new WaitForSeconds(speedBoostDuration);
        }
    }
}

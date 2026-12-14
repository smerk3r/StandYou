using UnityEngine;
using StandYou.Game;

namespace StandYou.Weapons
{
    public sealed class StandYouHitscanWeapon : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Camera aimCamera;

        [Header("Weapon")]
        [SerializeField, Min(0.01f)] private float roundsPerSecond = 8f;
        [SerializeField, Min(1f)] private float range = 120f;
        [SerializeField, Min(0f)] private float damage = 25f;
        [SerializeField] private LayerMask hitMask = ~0;

        private float nextShotTime;

        private void Awake()
        {
            if (aimCamera == null)
                aimCamera = GetComponentInChildren<Camera>();
        }

        private void Update()
        {
            if (aimCamera == null || Cursor.lockState != CursorLockMode.Locked)
                return;

            if (Input.GetMouseButton(0) && Time.time >= nextShotTime)
            {
                nextShotTime = Time.time + 1f / roundsPerSecond;
                Fire();
            }
        }

        private void Fire()
        {
            Ray ray = new Ray(aimCamera.transform.position, aimCamera.transform.forward);
            if (!Physics.Raycast(ray, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
                return;

            StandYouHealth health = hit.collider.GetComponentInParent<StandYouHealth>();
            if (health != null)
                health.ApplyDamage(damage);
        }
    }
}

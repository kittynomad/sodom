using AriUtils;
using TFOOL.Enemies.AI;
using System;
using System.Collections;
using UnityEngine;
using TFOOL.Audio;

namespace TFOOL.Enemies
{
    [RequireComponent(typeof(EnemyController))]
    public class EnemyHealth : MonoBehaviour, IKillable, IEnemySensor
    {
        [SerializeField, Tooltip("Maximum health of the enemy.")] private float _maxHealth;
        [SerializeField, Tooltip("The corpse prefab to spawn when the enemy is destroyed.")]
        private GameObject _corpseObject;
        [SerializeField, Tooltip("Force applied to the corpse when it is spawned.")] private float _corpseFlingStrength = 5f;
        [SerializeField, Tooltip("Allows this enemy to take damage from enemy hitboxes with these tags.  Can contain multiple tags.")]
        private FriendlyFireTags _friendlyFireTags;
        [Header("Stun")]
        [SerializeField, Tooltip("Toggles if the enemy should be stunned when taking damage.")]
        private bool shouldStun;
        [SerializeField, Tooltip("The amount of time after being stunned that the enemy can't be stunned again for.")]
        private float stunCooldown;
        [SerializeField] private StunnedState stunState;

        [SerializeField, ComponentReference] private EnemyController enemyController;
        [SerializeField, ShowIfNull] private Rigidbody2D rb;


        private float currentHealth;
        private bool isStunCooldown;

        [SerializeField] FMODAudioPlayer _fMODAudio;

        public event Action<GameObject, SenseType, bool> EntitySenseEvent;

        public FriendlyFireTags FriendlyFireTags => _friendlyFireTags;

        private void Reset()
        {
            enemyController = GetComponent<EnemyController>();
            rb = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            currentHealth = _maxHealth;
        }

        public bool OnDamage(float damageAmount, GameObject damageSource = null)
        {
            currentHealth -= damageAmount;
            EntitySenseEvent?.Invoke(damageSource, SenseType.Damage, true);

            if (currentHealth <= 0f)
                OnKill(damageSource);

            return currentHealth <= 0f;
        }

        public void OnStun()
        {
            if (shouldStun && !isStunCooldown)
            {
                // If the enemy is sucesssfully stunned, then set the stun cooldown.
                if (enemyController.SetState(stunState))
                {
                    StartCoroutine(StunCooldown());
                }
            }
        }

        public void ApplyKnockback(Vector2 knockbackForce)
        {
            // Update this if needed.
            rb.AddForce(knockbackForce, ForceMode2D.Impulse);
        }

        private IEnumerator StunCooldown()
        {
            isStunCooldown = true;
            yield return new WaitForSeconds(stunCooldown);
            isStunCooldown = false;
        }

        public void OnKill(GameObject damageSource = null)
        {
            if (_fMODAudio != null)
            {
                _fMODAudio.PlayOneShot("Death");
            }
            GameObject corpse = Instantiate(_corpseObject, transform.position, transform.rotation);
            if (damageSource != null)
            {
                Vector2 damageDir = Vector2.Normalize(transform.position - damageSource.transform.position);
                corpse.GetComponent<Rigidbody2D>().AddForce(damageDir * _corpseFlingStrength, ForceMode2D.Impulse);
            }
            EnemyService.DeadEnemies.Add(enemyController.Guid); // Log this enemy as dead, so it doesn't respawn until a reset.
            Destroy(gameObject);
        }

    }

}
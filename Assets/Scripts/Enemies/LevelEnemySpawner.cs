/************************************************************************
// File Name : LevelEnemySpawner.cs
// Author : Arcadia Koederitz
// Creation Date : 12/4/2026
// Last Modified : 12/4/2026
//
// Brief Description : Handles spawning 
*****************************************************************************/
using AriUtils;
using TFOOL;
using UnityEngine;

namespace TFOOL.Enemies
{
    [RequireComponent(typeof(ObjectGUID))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class LevelEnemySpawner : MonoBehaviour
    {
        [SerializeField] private EnemyController _enemy;
        [SerializeField, ComponentReference] private SpriteRenderer _enemyPreview;
        [SerializeField, ComponentReference] private ObjectGUID _enemyGuid;

        private void Reset()
        {
            _enemyPreview = GetComponent<SpriteRenderer>();
            _enemyPreview.hideFlags = HideFlags.NotEditable;
            _enemyPreview.color = new Color(1, 1, 1, 0.5f);
        }

        private void OnValidate()
        {
            // Update the EnemyPreview
            _enemyPreview.sprite = _enemy == null ? null : _enemy.SpriteRenderer.sprite;
        }

        private void Start()
        {
            if (!EnemyService.DeadEnemies.Contains(_enemyGuid)) // Prevent enemy from spawning if dead.
            {
                EnemyController enemy = Instantiate(_enemy, transform.position, transform.rotation, transform.parent);
                enemy.gameObject.name = enemy.gameObject.name.Replace("(Clone)", "");
                enemy.Guid.SetGuid(_enemyGuid);
            }
            Destroy(gameObject);
        }
    }
}

using NaughtyAttributes;
using TFOOL.Enemies;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TFOOL.Tests
{
    public class EnemyDeathTesting : MonoBehaviour
    {
        [Button]
        private void KillEnemies()
        {
            foreach(EnemyHealth enemy in FindObjectsByType<EnemyHealth>())
            {
                enemy.OnKill();
            }
        }

        [Button]
        private void ReloadScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}

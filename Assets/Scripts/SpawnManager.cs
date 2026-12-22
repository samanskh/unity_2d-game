using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField]
    private GameObject _enemyPrefab;
    [SerializeField]
    private GameObject _enemyContainer;
    [SerializeField]
    private bool _stopSpawning = false;
    [SerializeField]
    private GameObject[] _powerups;
    private bool _hasStartedSpawning;

    public void StartSpawning()
    {
        if (_hasStartedSpawning || _stopSpawning)
            return;

        _hasStartedSpawning = true;
        StartCoroutine(SpawnEnemyRoutine());
        if (_powerups != null && _powerups.Length > 0)
        {
            StartCoroutine(SpawnPowerupRoutine());
        }
    }

    //spawn game object every 5 seconds
    //create a coroutine of type IEnumerator which let us use yield return
    IEnumerator SpawnEnemyRoutine()
    {
        //yield return null; //wait 1 frame then the next line runs
        yield return new WaitForSeconds(3f); //wait 3 s after asteroid explosion
        while (!_stopSpawning)
        {
            Vector3 SpawnPos = new Vector3(Random.Range(-8f, 8f), 7, 0);
            GameObject newEnemy = Instantiate(_enemyPrefab,SpawnPos,Quaternion.identity);
            newEnemy.transform.parent = _enemyContainer.transform; //inkaro kardim hierarchy sholuq nashe
            yield return new WaitForSeconds(5.0f); // wait 5 seconds ...

        }
    }
    IEnumerator SpawnPowerupRoutine()
    {
        yield return new WaitForSeconds(3f); //wait 3 s after asteroid explosion
        while (!_stopSpawning)
        {
            Vector3 posToSpawn = new Vector3(Random.Range(-8f,8f),7, 0);
            int randomPowerup = Random.Range(0, _powerups.Length);
            Instantiate(_powerups[randomPowerup], posToSpawn, Quaternion.identity);
            yield return new WaitForSeconds(Random.Range(4,8));
                             // vaghti int mizani mishe ta 7 vali age float mizadi mishod ta khod 8
        }
    }
    public void onPlayerDeath()
    {
        _stopSpawning = true;
    }
}

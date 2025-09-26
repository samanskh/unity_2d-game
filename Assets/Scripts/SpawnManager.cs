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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
    //    StartCoroutine(SpawnEnemyRoutine());
    //    StartCoroutine(SpawnPowerupRoutine());
    //}
    public void StartSpawning()
    {
        StartCoroutine(SpawnEnemyRoutine());
        StartCoroutine(SpawnPowerupRoutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //spawn game object every 5 seconds 
    //create a coroutine of type IEnumerator which let us use yield return
    IEnumerator SpawnEnemyRoutine()
    {
        //yield return null; //wait 1 frame then the next line runs
        yield return new WaitForSeconds(3f); //wait 3 s after astroid explosion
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
        yield return new WaitForSeconds(3f); //wait 3 s after astroid explosion
        while (!_stopSpawning)
        {
            Vector3 posToSpawn = new Vector3(Random.Range(-8f,8f),7, 0);
            int randomPowerup = Random.Range(0, 3); //0,1,2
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

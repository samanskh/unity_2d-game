using UnityEngine;

public class Astroid : MonoBehaviour
{
    [SerializeField]
    private float _rotateSpeed = 15f;
    [SerializeField]
    private GameObject _explosionPrefab;
    [SerializeField]
    private SpawnManager _spawnManager;
    private bool _hasExploded;

    void Start()
    {
        if (_spawnManager == null)
        {
            _spawnManager = FindAnyObjectByType<SpawnManager>();
        }
    }

    void Update()
    {
        transform.Rotate(Vector3.forward * _rotateSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_hasExploded || !other.CompareTag("Laser"))
            return;

        _hasExploded = true;
        Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
        Destroy(other.gameObject);
        if (_spawnManager != null)
        {
            _spawnManager.StartSpawning();
        }
        Destroy(gameObject);
    }
}

using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private float _speed = 4f;

    private Player _player;
    private Animator _anim;
    private bool _isDying;

    void Start()
    {
        _player = FindAnyObjectByType<Player>();
        _anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (_isDying)
            return;

        transform.Translate(Vector3.down * _speed * Time.deltaTime);
        if (transform.position.y < -5f)
        {
            transform.position = new Vector3(Random.Range(-8f, 8f), 7, 0);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isDying)
            return;

        if (other.CompareTag("Player") && other.TryGetComponent<Player>(out var player))
        {
            StartDeath();
            player.Damage();
        }
        else if (other.CompareTag("Laser"))
        {
            StartDeath();
            Destroy(other.gameObject);
            if (_player != null)
            {
                _player.AddScore();
            }
        }
    }

    private void StartDeath()
    {
        _isDying = true;
        _anim.SetTrigger("OnEnemyDeath");
        Destroy(gameObject, 2.8f);
    }
}

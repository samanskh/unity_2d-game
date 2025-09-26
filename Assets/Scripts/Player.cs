using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float _speed = 8f;
    private float _speedMultiplier = 2;
    [SerializeField]
    private GameObject bullet;
    [SerializeField]
    private GameObject _tripleShotPrefab;
    [SerializeField]
    private float _fireRate = 0.5f;
    [SerializeField]
    private float _canFire = -1f;
    [SerializeField]
    private int _lives = 3;
    private SpawnManager _spawnManager;

    private bool _isTripleShotActive = false;
    private bool _isShieldsActive = false;
    
    [SerializeField]
    private GameObject _shieldsVisualizer;
    [SerializeField]
    private GameObject _rightEngine, _leftEngine;
    
    [SerializeField]
    private int _score;
    private UIManager _uiManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = new Vector3(0, 0, 0);
        _spawnManager = GameObject.Find("Spawn_Manager").GetComponent<SpawnManager>();
        _uiManager = GameObject.Find("Canvas").GetComponent<UIManager>();
        if (_spawnManager == null )
        {
            Debug.LogError("the spawn manager is null.");
        }
        if (_uiManager == null)
        {
            Debug.LogError("UI manager is null.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        calculateMethod();
        //Time.time => how long is the game started
        if (Input.GetKeyDown(KeyCode.Space) && Time.time > _canFire)
        {
            FireLaser();
        }
    }

    void FireLaser()
    {
        _canFire = Time.time + _fireRate;
        // Debug.Log("Space key pressed");  
        //Instantiate(bullet, transform.position, Quaternion.identity);
        if (_isTripleShotActive)
        {
            Instantiate(_tripleShotPrefab,transform.position + new Vector3(-0.4f,0,0),Quaternion.identity);
        }
        else
        {
            Instantiate(bullet, new Vector3(transform.position.x, transform.position.y + 1.05f, 0), Quaternion.identity);   //or transform.position + new Vector3(0,0.8f,0);
        }
        
    }

    void calculateMethod()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        // transform.Translate(Vector3.right * horizontalInput * _speed * Time.deltaTime);
        // transform.Translate(Vector3.up * verticalInput * _speed * Time.deltaTime);
        Vector3 direction =  new Vector3(horizontalInput,verticalInput,0);

        transform.Translate(direction * _speed * Time.deltaTime);

        // if(transform.position.y >= 0)
        // {
        //     transform.position = new Vector3(transform.position.x,0,0);
        // }
        // else if(transform.position.y <=-3.8f)
        // {
        //     transform.position = new Vector3(transform.position.x,-3.8f,0);
        // }
        transform.position = new Vector3(transform.position.x,Mathf.Clamp(transform.position.y,-3.8f,0),0);

        if(transform.position.x > 11.3f)
        {
            transform.position = new Vector3(-11.3f,transform.position.y,0);
        }
        else if(transform.position.x<-11.3f)
        {
            transform.position = new Vector3(11.3f,transform.position.y,0);
        }
    }
    public void Damage() //public to have access in like enemy
    {
        if (_isShieldsActive)
        {
            _isShieldsActive = false;
            _shieldsVisualizer.SetActive(false);
            return;
        }
        _lives -- ;

        if(_lives == 2)
        {
            _leftEngine.SetActive(true);
        }
        else if(_lives == 1)
        {
            _rightEngine.SetActive(true);
        }
        _uiManager.UpdateLives(_lives);
        
        if(_lives == 0)
        {
            //comunicate with spawn manager
            _spawnManager.onPlayerDeath();
            Destroy(this.gameObject);
        }
    }

    public void TripleShotActive()
    {
        _isTripleShotActive = true;
        StartCoroutine(TripleShotPowerDownRoutine());
    }
    IEnumerator TripleShotPowerDownRoutine()  //kolan baraye sabr kardan intori bayad bezanim hata yebar sabr kardan
    {
        yield return new WaitForSeconds(5f);
        _isTripleShotActive = false;
    }
    public void SpeedBoostActive()
    {
        _speed *= _speedMultiplier;
        StartCoroutine(SpeedBoostPowerDownRoutine());
    }
    IEnumerator SpeedBoostPowerDownRoutine()
    {
        yield return new WaitForSeconds(5f);
        _speed /= _speedMultiplier;
    }
    public void ShieldsActive()
    {
        _isShieldsActive = true;
        _shieldsVisualizer.SetActive(true);
    }
    public void AddScore()
    {
        _score += 10;
        _uiManager.UpdateScore(_score);
    }
}

using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private float _speed = 4f;
    private Player _player;
    private Animator _anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _player = GameObject.Find("Player").GetComponent<Player>();
        if(_player == null )
        {
            Debug.LogError("the player is null.");
        }
        _anim = GetComponent<Animator>();
        if(_anim == null )
        {
            Debug.LogError("the animator is null.");
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.down * _speed * Time.deltaTime);
        if(transform.position.y < -5f)
        {
            transform.position = new Vector3(Random.Range(-8f,8f),7,0);
        }
    }
    private void OnTriggerEnter2D(Collider2D other) //other is who collided with this
    {
        // Debug.Log("hit:" + other.transform.name);

        if(other.tag == "Player") // if player: damage player and destory us(enemy)
        {
            //other.transform.GetComponent<Player>().Damage();  //script comunication => dar<> har componenti bekhai dastresi dashte bashi mishe mesl mesh render tanha chizi ke adi dast resi dari transforme
            Player player = other.transform.GetComponent<Player>();   //type player is name of the component it could be like mesh renderer
            if(player != null)  //did this if for mohkam kari ke age masalan tik script roshan nabud error nade
            {
                player.Damage();
            }
            _anim.SetTrigger("OnEnemyDeath");
            _speed = 0;
            Destroy(this.gameObject, 2.8f); //destroy after 2.8 seconds to let the animation play
        }

        if (other.tag == "Laser")  //if laser: destroy laser and enemy
        {
            Destroy(other.gameObject);
            //Player player = GameObject.Find("Player").GetComponent<Player>();  nemishe hardafe find kone ke pas hamun aval ye object barash taEn mikonim
            if (_player != null)
            {
                _player.AddScore();
            }
            _anim.SetTrigger("OnEnemyDeath");
            _speed = 0; //to avoid double damage because it destroys after 2.8 s
            Destroy(this.gameObject , 2.8f);
        }
    }
}

using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField]
    private float _speed = 8f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.up * _speed * Time.deltaTime);
        if(transform.position.y > 7f)
        {
            if(transform.parent != null) // dar triple shot laser ham nabud she object triple shot mimune (dar hierarchy bebin)
            {
                Destroy(transform.parent.gameObject);
            }
            Destroy(this.gameObject);

            //destroy after 5 seconds
            // Destroy(this.gameObject,5f);
        }
    }
}

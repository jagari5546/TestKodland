using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float speed = 8f;
    [SerializeField] float lifetime = 5f;
    Vector3 direction;
    
    void Start()
    {
        Destroy(gameObject, lifetime);
    }
    public void setDirection(Vector3 dir)
    {
        direction = dir.normalized;
    }

    void FixedUpdate()
    {
        transform.position += direction * speed * Time.deltaTime;
        speed += 1f;

        Collider[] targets = Physics.OverlapSphere(transform.position, 1);
        foreach (var item in targets)
        {
            if (item.tag == "Enemy")
            {
                Destroy(item.gameObject);
                Destroy(gameObject);
            }
        }
    }
}

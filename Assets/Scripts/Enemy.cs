using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 2f;
    public float health = 100f;

    private Vector3 startPos;
    private float moveDistance = 4f;
    private bool movingForward = true;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float offset = Vector3.Distance(transform.position, startPos);

        if (offset >= moveDistance)
            movingForward = false;
        else if (offset <= 0.1f)
            movingForward = true;

        Vector3 direction = movingForward ? Vector3.forward : Vector3.back;
        transform.Translate(direction * speed * Time.deltaTime);
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
            Destroy(gameObject);
    }
}

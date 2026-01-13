using UnityEngine;
using System.Collections;

public class Tower : MonoBehaviour
{
    public float visionRange = 6f;
    public float checkDelay = 2.5f;

    [Header("Combat")]
    public float fireRate = 1f;
    public Bullet bulletPrefab;
    public Transform firePoint;

    private float fireTimer;
    private Enemy currentTarget;
    private LineRenderer lineRenderer;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.enabled = false;

        StartCoroutine(CheckForEnemies());
    }

    IEnumerator CheckForEnemies()
    {
        while (true)
        {
            FindNearestEnemy();
            yield return new WaitForSeconds(checkDelay);
        }
    }

    void Update()
    {
        if (currentTarget == null)
        {
            lineRenderer.enabled = false;
            return;
        }

        float distance = Vector3.Distance(transform.position, currentTarget.transform.position);

        if (distance > visionRange)
        {
            ClearTarget();
            return;
        }

        AimLaser();
        Shoot();
    }

    void AimLaser()
    {
        lineRenderer.enabled = true;
        lineRenderer.SetPosition(0, firePoint.position);
        lineRenderer.SetPosition(1, currentTarget.transform.position);
    }

    void Shoot()
    {
        fireTimer += Time.deltaTime;
        if (fireTimer >= fireRate)
        {
            fireTimer = 0f;

            Bullet bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            bullet.SetTarget(currentTarget.transform);
        }
    }

    void FindNearestEnemy()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, visionRange);

        float shortestDistance = Mathf.Infinity;
        Enemy nearestEnemy = null;

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                float dist = Vector3.Distance(transform.position, hit.transform.position);
                if (dist < shortestDistance)
                {
                    shortestDistance = dist;
                    nearestEnemy = hit.GetComponent<Enemy>();
                }
            }
        }

        currentTarget = nearestEnemy;
    }

    void ClearTarget()
    {
        currentTarget = null;
        lineRenderer.enabled = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, visionRange);
    }
}

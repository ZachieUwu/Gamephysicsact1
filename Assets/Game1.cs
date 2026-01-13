using NUnit.Framework.Interfaces;
using UnityEngine;
using static UnityEditor.Progress;

public class Game1 : MonoBehaviour
{
    public float damage = 20f;
    public float rad = 50f;

    public GameObject turret;

    void Start()
    {

    }
    private void Update()
    {
        HitEnemy();
    }

    void HitEnemy()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, rad);

        float closestDistance = Mathf.Infinity;
        GameObject closestEnemy = null;

        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("Enemy"))
                continue;

            float distance = Vector3.Distance(turret.transform.position,hit.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = hit.gameObject;
            }
        }

        if (closestEnemy != null)
        {
            Destroy(closestEnemy, 3f);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, rad);
        Gizmos.color = Color.white;
    }
}

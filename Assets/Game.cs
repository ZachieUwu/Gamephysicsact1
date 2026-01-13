using UnityEngine;

public class Game : MonoBehaviour
{
    public float damage = 20f;

    public MeshRenderer EnRenderer;
    void Start()
    {
        SphereCollider sc = gameObject.GetComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = 5f;

        Destroy(gameObject, 1.5f);
    }

    // Update is called once per frame
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnRenderer = other.GetComponent<MeshRenderer>();
            EnRenderer.material.color = Color.white;
            Debug.Log("Minecraft is real");
        }
    }
}

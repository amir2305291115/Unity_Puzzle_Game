using UnityEngine;

public class Collectible : MonoBehaviour
{
    public enum Kind { Gem, Trap, Goal }
    public Kind kind;

    void Start()
    {
        if (kind == Kind.Gem && GameManager.I != null) GameManager.I.gemsLeft++;
    }

    void Update()
    {
        if (kind == Kind.Gem) transform.Rotate(0f, 120f * Time.deltaTime, 0f, Space.World);
        if (kind == Kind.Gem) // gentle bob
        {
            var p = transform.position;
            p.y = 0.8f + Mathf.Sin(Time.time * 3f + transform.position.x) * 0.15f;
            transform.position = p;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerMovement>() == null) return;
        if (GameManager.I == null) return;
        GameManager.I.Hit(kind);
        if (kind != Kind.Goal) Destroy(gameObject);
    }
}

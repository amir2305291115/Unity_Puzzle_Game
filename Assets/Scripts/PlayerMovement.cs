using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 7f;
    Rigidbody rb;
    Vector3 input;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        // zero friction so the cube never sticks to walls
        var col = GetComponent<Collider>();
        if (col != null)
        {
            col.material = new PhysicsMaterial("NoFriction")
            {
                dynamicFriction = 0f,
                staticFriction = 0f,
                frictionCombine = PhysicsMaterialCombine.Minimum
            };
        }
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;
        float x = 0f, z = 0f;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1f;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1f;
        if (k.wKey.isPressed || k.upArrowKey.isPressed) z += 1f;
        if (k.sKey.isPressed || k.downArrowKey.isPressed) z -= 1f;
        input = new Vector3(x, 0f, z).normalized;
    }

    void FixedUpdate()
    {
        Vector3 v = input * speed;
        v.y = rb.linearVelocity.y;
        rb.linearVelocity = v;
    }
}

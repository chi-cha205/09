using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class atari : MonoBehaviour
{
    private bool hitPlayer = false;

    private void OnCollisionEnter(Collision obj)
    {
        if (obj.gameObject.name == "ThirdPersonController")
        {
            hitPlayer = true;
        }
    }

    void Update()
    {
        if (hitPlayer)
        {
            Rigidbody rb = GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.isKinematic = true;
            }

            transform.Translate(0, 0.1f, 0);

            if (transform.position.y > 75.5f)
            {
                Destroy(gameObject);
            }
        }
    }
}
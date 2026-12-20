
using UnityEngine;

public class HandColliderScript : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger Enters");

        if (other.CompareTag("Goomba"))
        {
            Debug.Log("KILLED");

            GoombaEnemy goomba = other.GetComponent<GoombaEnemy>();

            if (goomba != null)
            {
                goomba.Kill();
            }
        }
    }
}

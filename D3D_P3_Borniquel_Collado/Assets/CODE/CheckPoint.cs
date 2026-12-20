
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public Transform transformCheckpoint;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            MarioController mario = other.GetComponent<MarioController>();

            if (mario != null)
            {
                mario.SetCheckpoint(transformCheckpoint);
                Debug.Log("Checkpoint activado!");
            }
        }
    }
}

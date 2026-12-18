using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class GoombaEnemy : MonoBehaviour
{
    public int l_Damage=1;
    public float l_AttackCooldown=1;
    public float l_Cooldown=0;
    MarioController player;
    public void Kill()
    {
        gameObject.SetActive(false);
    }

    private void Start()
    {
        player = FindFirstObjectByType<MarioController>();
    }

    public void Update()
    {
        l_Cooldown += Time.deltaTime;
    }

    private void OnTriggerStay(Collider other)
    {
        MarioController l_Player = other.GetComponent<MarioController>();

        if (other.CompareTag("Player"))
        {
            if (l_Cooldown>=l_AttackCooldown)
            {
                l_Player.m_Life -= l_Damage;
                l_Cooldown = 0;
            }
            
        }
    }



}

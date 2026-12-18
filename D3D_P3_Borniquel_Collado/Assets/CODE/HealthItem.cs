using UnityEngine;

public class Health : Item
{

    public float HealthPoints = 1/8;
    MarioController m_Player;
    LifeUI m_LifeUI;
    private void Start()
    {
        m_Player = FindObjectOfType<MarioController>();
    }
    public override bool CanPick()
    {
        if (m_Player.m_Life >= m_Player.m_MaxLife) return false;
        else return true;
    }
    public override void Pick()
    {
        m_Player.m_Life += HealthPoints;
        base.Pick();


    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && CanPick())
        {
            Pick();
        }
    }
}

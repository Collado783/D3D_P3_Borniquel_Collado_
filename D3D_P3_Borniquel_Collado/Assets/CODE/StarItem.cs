using UnityEngine;

public class StarItem : Item
{

    public int StarHealth = 1;
    MarioController m_Player;
    private void Start()
    {
        m_Player = FindObjectOfType<MarioController>();
    }
    public override bool CanPick()
    {
        return true;
    }
    public override void Pick()
    {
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

using UnityEngine;

public class ScoreManager : MonoBehaviour
{

    public delegate void OnCoinAddedFr(int coins);
    public event OnCoinAddedFr m_OnCoinAddedFr;
    int m_coins=0;
    void Awake()
    {
        DependencyInjector.AddDependency<ScoreManager>(this);
    }

    public void AddCoins()
    {
        this.m_coins += 1;
        m_OnCoinAddedFr?.Invoke(m_coins);
    }

    public float getPoints()
    {
        return m_coins;
    }
}

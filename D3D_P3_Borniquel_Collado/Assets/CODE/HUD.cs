using UnityEngine;
using TMPro;
using static ScoreManager;

public class HUD : MonoBehaviour
{
    public TMP_Text score;

    private void Start()
    {
        DependencyInjector.GetDependency<ScoreManager>().m_OnCoinAddedFr+=OnCoinAdded;
    }
    private void OnCoinAdded(int coins)
    {
        score.text = coins.ToString();  
    }

    private void OnDestroy()
    {
        DependencyInjector.GetDependency<ScoreManager>().m_OnCoinAddedFr -= OnCoinAdded;

    }


}

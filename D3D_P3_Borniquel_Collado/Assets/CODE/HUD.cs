using UnityEngine;
using TMPro;

public class HUD : MonoBehaviour
{
    public TMP_Text score;
    public TMP_Text lives;

    private void Start()
    {
        DependencyInjector.GetDependency<ScoreManager>().m_OnCoinAddedFr += OnCoinAdded;

        GameController.GetGameController().SetHUD(this);

        OnLifeTaken(GameController.GetGameController().GetCurrentLives());
    }

    private void OnCoinAdded(int coins)
    {
        score.text = coins.ToString();
    }

    public void OnLifeTaken(int livesTaken)
    {
        lives.text = livesTaken.ToString();
    }

    private void OnDestroy()
    {
        DependencyInjector.GetDependency<ScoreManager>().m_OnCoinAddedFr -= OnCoinAdded;
    }
}
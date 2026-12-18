using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static ScoreManager;

public class HUD : MonoBehaviour
{
    public TMP_Text score;
    public float m_TimeToHide=2;
    public float m_Cooldown=0;
    public GameObject m_LifeImage;

    private void Start()
    {
        DependencyInjector.GetDependency<ScoreManager>().m_OnCoinAddedFr+=OnCoinAdded;
    }

    private void Update()
    {
        //m_Cooldown += Time.deltaTime;
        //if (m_TimeToHide<=m_Cooldown)
        //{
        //    m_LifeImage.SetActive(false);
        //}
        //else
        //{

        //}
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

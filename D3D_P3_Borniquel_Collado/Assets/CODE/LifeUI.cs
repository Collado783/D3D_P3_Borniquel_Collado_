
using UnityEngine;
using UnityEngine.UI;

public class LifeUI : MonoBehaviour
{
    public Image m_LifeImg;
    public RectTransform m_LifeUI;

    MarioController player;
    public RectTransform m_StartPosition;
    public RectTransform m_EndPosition;

    public float m_LerpSpeed = 1.5f;
    public float m_ShowDuration = 2f;

    float m_PreviousLife;
    float m_Timer;

    bool m_IsMovingIn;
    bool m_IsMovingOut;
    bool m_IsShowing;

    void Start()
    {
        player = FindFirstObjectByType<MarioController>();

        m_PreviousLife = player.m_Life;

        m_LifeUI.anchoredPosition = m_StartPosition.anchoredPosition;
    }

    void Update()
    {
        m_LifeImg.fillAmount = player.m_Life / player.m_MaxLife;

        if (player.m_Life != m_PreviousLife)
        {
            m_PreviousLife = player.m_Life;

            m_IsMovingIn = true;
            m_IsMovingOut = false;
            m_IsShowing = false;

            m_Timer = 0;
        }

        if (m_IsMovingIn)
        {
            m_LifeUI.anchoredPosition = Vector2.Lerp(m_LifeUI.anchoredPosition,m_EndPosition.anchoredPosition,Time.deltaTime * m_LerpSpeed);

            if (Vector2.Distance(m_LifeUI.anchoredPosition, m_EndPosition.anchoredPosition) < 0.1f)
            {
                m_LifeUI.anchoredPosition = m_EndPosition.anchoredPosition;
                m_IsMovingIn = false;
                m_IsShowing = true;
                m_Timer = 0;
            }
        }


        if (m_IsShowing)
        {
            m_Timer += Time.deltaTime;

            if (m_Timer >= m_ShowDuration)
            {
                m_IsShowing = false;
                m_IsMovingOut = true;
            }
        }

        if (m_IsMovingOut)
        {
            m_LifeUI.anchoredPosition = Vector2.Lerp(m_LifeUI.anchoredPosition, m_StartPosition.anchoredPosition, Time.deltaTime * m_LerpSpeed);

            if (Vector2.Distance(m_LifeUI.anchoredPosition, m_StartPosition.anchoredPosition) < 0.1f)
            {
                m_LifeUI.anchoredPosition = m_StartPosition.anchoredPosition;
                m_IsMovingOut = false;
            }
        }
    }
}

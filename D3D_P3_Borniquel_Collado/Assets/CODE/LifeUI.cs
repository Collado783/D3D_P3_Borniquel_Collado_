using UnityEngine;
using System.Threading;
using TreeEditor;
using UnityEngine.UI;
public class LifeUI : MonoBehaviour
{
    public Image m_LifeImg;
    MarioController player;


    void Start()
    {
        player = FindFirstObjectByType<MarioController>();
    }

    void Update()
    {
        m_LifeImg.fillAmount = player.m_Life / player.m_MaxLife;   
    }
}

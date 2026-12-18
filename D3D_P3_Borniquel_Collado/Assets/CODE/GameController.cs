
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameController : MonoBehaviour
{
    public Transform m_DestroyObjects;

    public static GameController m_GameController = null;

    public KeyCode m_RestartKeyCode = KeyCode.X;

    MarioController m_Player;
    HUD m_HUD;

    public GameObject gameOverUI;
    public GameObject noLifeLeft;
    public GameObject xRestart;
    public bool GameOverScreen = false;

    public int m_MaxLives = 3;
    int m_CurrentLives;

    List<IRestartGameElement> m_RestartGameElements = new List<IRestartGameElement>();

    public interface IRestartGameElement
    {
        void RestartGame();
    }

    public void AddRestartGameElement(IRestartGameElement RestartGameElement)
    {
        if (!m_RestartGameElements.Contains(RestartGameElement))
        {
            m_RestartGameElements.Add(RestartGameElement);
        }
    }

    private void Awake()
    {
        if (m_GameController == null)
        {
            m_GameController = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        m_CurrentLives = m_MaxLives;

        if (gameOverUI != null)
            gameOverUI.SetActive(false);
    }

    static public GameController GetGameController()
    {
        return m_GameController;
    }

    public void SetPlayer(MarioController Player)
    {
        m_Player = Player;
    }

    public MarioController GetPlayer()
    {
        return m_Player;
    }

    public void SetHUD(HUD hud)
    {
        m_HUD = hud;


        m_HUD.OnLifeTaken(m_CurrentLives);
    }

    public int GetCurrentLives()
    {
        return m_CurrentLives;
    }

    IEnumerator RestartGame()
    {
        if (m_CurrentLives <= 0)
        {
            noLifeLeft.SetActive(true);
            xRestart.SetActive(false);
            yield break;
        }

        // Quitar una vida
        m_CurrentLives--;

        // Actualizar HUD
        if (m_HUD != null)
        {
            m_HUD.OnLifeTaken(m_CurrentLives);
        }

        GameOverScreen = false;

        if (gameOverUI != null)
            gameOverUI.SetActive(false);

        // Buscar al jugador si no está asignado
        if (m_Player == null)
        {
            m_Player = FindFirstObjectByType<MarioController>();
        }

        if (m_Player == null)
        {
            Debug.LogError("No se encuentra ningún MarioController.");
            yield break;
        }

        // Destruir objetos temporales
        if (m_DestroyObjects != null)
        {
            for (int i = m_DestroyObjects.childCount - 1; i >= 0; i--)
            {
                Destroy(m_DestroyObjects.GetChild(i).gameObject);
            }
        }

        // Reiniciar jugador
        m_Player.RestartGame();

        // Reiniciar otros elementos
        foreach (IRestartGameElement l_RestartGameElement in m_RestartGameElements)
        {
            if (l_RestartGameElement != m_Player)
            {
                l_RestartGameElement.RestartGame();
            }
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yield return null;
    }

    private void Update()
    {
        if (GameOverScreen && Input.GetKeyDown(m_RestartKeyCode))
        {
            StartCoroutine(RestartGame());
        }
    }

    public void GameOverUI()
    {
        if (GameOverScreen)
            return;

        GameOverScreen = true;

        if (gameOverUI != null)
            gameOverUI.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}

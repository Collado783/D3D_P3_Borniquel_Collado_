
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using static GameController;

public class MarioController : MonoBehaviour, IRestartGameElement
{
    Vector3 m_StartPosition;
    Quaternion m_StartRotation;

    public Camera m_Camera;
    CharacterController m_CharacterController;
    public Animator m_Animator;

    public Collider m_GroundCheckerCollider;

    public float m_PlatformMaxAngle = 30f;

    public float m_VerticalSpeed = 0f;
    public float m_JumpSpeed1 = 7f;
    public float m_JumpSpeed2 = 9f;
    public float m_JumpSpeed3 = 11f;
    private int m_JumpCount = 0;
    private float m_JumpComboTimer = 0;

    public float m_LongJumpVerticalSpeed = 5f;
    public float m_LongJumpHorizontalSpeed = 12f;
    public float m_LongJumpDuration = 0.6f;

    private bool m_IsLongJumping = false;
    private float m_LongJumpTimer = 0f;

    
    public float m_WallJumpHorizontalSpeed = 8f;
    public float m_WallJumpDuration = 0.2f;

    private bool m_IsTouchingWall = false;
    private Vector3 m_WallNormal;

    private bool m_IsWallJumping = false;
    private float m_WallJumpTimer = 0f;
    private Vector3 m_WallJumpDirection;

    public Transform m_CenterMario;
    public float m_MaxAngleToKillWithFeet = 30;
    public float m_KillEnemyJumpSpeed = 8;

    bool m_OnGround = false;

    public float m_PunchCooldown =0;

    public float m_WalkSpeed = 4.0f;
    public float m_RunSpeed = 8f;
    public float m_RotationLerpPct = 10f;

    public float m_BridgeForce = 10;

    public GameObject m_RightHandCollider;
    public GameObject m_LeftHandCollider;
    public GameObject m_KickCollider;

    public float m_Life;
    public float m_MaxLife = 8;

    private bool m_SpecialIdlePlayed = false;
    private float m_IdleTimer = 0f;

    [Header("Input")]
    public Key m_RightKeyControl = Key.D;
    public Key m_LeftKeyControl = Key.A;
    public Key m_ForwardKeyControl = Key.W;
    public Key m_BackKeyControl = Key.S;
    public Key m_RunKeyControl = Key.LeftShift;
    public Key m_JumpKeyControl = Key.Space;
    public Key m_DebugKeyControl = Key.R;
    public Key m_CrouchKeyControl = Key.LeftCtrl;
    public Key m_HurtKeyControl = Key.P;

    Collider m_AttachedPlatform;

    public int m_PunchMouseButton = 0;
    public bool m_IsPunching = false;
    float m_LastPunchInitTime = 0;
    public float m_PunchCOmboTime = 1;
    int m_PunchId = -1;
    public int Score = 0;
    GameController gameController;
    private void Awake()
    {
        m_CharacterController = GetComponent<CharacterController>();
        m_Animator = GetComponent<Animator>();
        
    }

    private void Start()
    {
        gameController = FindObjectOfType<GameController>();
        m_StartPosition = transform.position;
        m_StartRotation = transform.rotation;

        m_RightHandCollider.SetActive(false);
        m_LeftHandCollider.SetActive(false);
        m_KickCollider.SetActive(false);

        m_Life = m_MaxLife;

        GameController.GetGameController().SetPlayer(this);
        GameController.GetGameController().AddRestartGameElement(this);
    }

    private void Update()
    {
        if (GameController.GetGameController().GameOverScreen)
            return;

        Vector3 l_Right = m_Camera.transform.right;
        Vector3 l_Forward = m_Camera.transform.forward;

        l_Right.y = 0;
        l_Forward.y = 0;

        l_Right.Normalize();
        l_Forward.Normalize();

        Vector3 l_Direction = Vector3.zero;

        UpdatePunch();

        Debug.Log(m_JumpComboTimer);

        if (Keyboard.current[m_RightKeyControl].isPressed)
        {
            l_Direction = l_Right;
        }
        else if (Keyboard.current[m_LeftKeyControl].isPressed)
        {
            l_Direction = -l_Right;
        }

        if (Keyboard.current[m_ForwardKeyControl].isPressed)
        {
            l_Direction += l_Forward;
        }
        else if (Keyboard.current[m_BackKeyControl].isPressed)
        {
            l_Direction -= l_Forward;
        }

        bool l_IsMoving = l_Direction.sqrMagnitude > 0.5f;

        if (l_IsMoving || !m_OnGround || m_IsPunching)
        {
            m_IdleTimer = 0f;
            m_SpecialIdlePlayed = false;

            m_Animator.ResetTrigger("SpecialIdle");
        }
        else if (!m_SpecialIdlePlayed)
        {
            m_IdleTimer += Time.deltaTime;
            if (m_IdleTimer >= 10f)
            {
                m_Animator.SetTrigger("SpcIdle");
                m_IdleTimer = 0f;

            }
        }
        else
        {
            m_IdleTimer = 0f;
        }

        float l_AnimatorSpeed = 0;
        float l_Speed = m_WalkSpeed;

        l_Direction.Normalize();

        if (l_IsMoving)
        {
            if (Keyboard.current[m_RunKeyControl].isPressed && m_OnGround)
            {
                l_Speed = m_RunSpeed;
                l_AnimatorSpeed = 1f;
            }
            else
            {
                l_AnimatorSpeed = 0.3f;
            }

            Quaternion l_DesiredRotation = Quaternion.LookRotation(l_Direction);

            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                l_DesiredRotation,
                m_RotationLerpPct * Time.deltaTime
            );
        }

        // SALTO
        if (Keyboard.current[m_JumpKeyControl].wasPressedThisFrame)
        {
            // WALL JUMP
            if (!m_OnGround && m_IsTouchingWall)
            {
                m_IsWallJumping = true;
                m_WallJumpTimer = 0f;

                // Fuerza vertical igual al Jump 1
                m_VerticalSpeed = m_JumpSpeed1;

                // Dirección contraria a la pared
                m_WallJumpDirection = m_WallNormal;

                // Girar a Mario hacia donde salta
                transform.rotation = Quaternion.LookRotation(m_WallJumpDirection);

                // Animación
                m_Animator.SetTrigger("WallJump");

                // Desactivar otros saltos especiales
                m_IsLongJumping = false;
                m_Animator.SetBool("LongJumping", false);

                m_IsTouchingWall = false;
            }

            // SALTO NORMAL
            else if (m_OnGround)
            {
                m_JumpComboTimer = 0;

                if (Keyboard.current[m_CrouchKeyControl].isPressed)
                {
                    m_IsLongJumping = true;
                    m_LongJumpTimer = 0f;

                    m_VerticalSpeed = m_LongJumpVerticalSpeed;

                    m_Animator.SetTrigger("Jumped");
                    m_Animator.SetTrigger("LongJump");
                    m_Animator.SetBool("LongJumping", true);

                    m_JumpCount = 0;
                }
                else
                {
                    m_IsLongJumping = false;
                    m_Animator.SetBool("LongJumping", false);

                    if (m_JumpCount == 0)
                        m_VerticalSpeed = m_JumpSpeed1;
                    else if (m_JumpCount == 1)
                        m_VerticalSpeed = m_JumpSpeed2;
                    else
                        m_VerticalSpeed = m_JumpSpeed3;

                    m_Animator.SetInteger("JumpId", m_JumpCount);
                    m_Animator.SetTrigger("Jumped");

                    m_JumpCount++;

                    if (m_JumpCount > 2)
                        m_JumpCount = 0;
                }
            }
        }

        m_Animator.SetFloat("Speed", l_AnimatorSpeed);

        // MOVIMIENTO HORIZONTAL
        if (m_IsLongJumping)
        {
            m_LongJumpTimer += Time.deltaTime;

            Vector3 l_LongJumpDirection = transform.forward;

            l_Direction = l_LongJumpDirection * m_LongJumpHorizontalSpeed * Time.deltaTime;

            if (m_LongJumpTimer >= m_LongJumpDuration)
            {
                m_IsLongJumping = false;
            }
        }
        else if (m_IsWallJumping)
        {
            m_WallJumpTimer += Time.deltaTime;
            m_Animator.SetTrigger("WallJump");

            l_Direction = m_WallJumpDirection *
                          m_WallJumpHorizontalSpeed *
                          Time.deltaTime;

            if (m_WallJumpTimer >= m_WallJumpDuration)
            {
                m_IsWallJumping = false;
            }
        }
        else
        {
            l_Direction *= l_Speed * Time.deltaTime;
        }


        // GRAVEDAD
        if (m_OnGround && m_VerticalSpeed < 0)
        {
            m_VerticalSpeed = -2f;
        }
        else
        {
            m_VerticalSpeed += Physics.gravity.y * Time.deltaTime;
        }

        // MOVIMIENTO VERTICAL
        l_Direction.y = m_VerticalSpeed * Time.deltaTime;

        // ÚNICO MOVIMIENTO DEL CHARACTER CONTROLLER
        CollisionFlags l_CollisionFlags = m_CharacterController.Move(l_Direction);

        // COMPROBAR SUELO
        m_OnGround = (l_CollisionFlags & CollisionFlags.Below) != 0;

        // COMPROBAR TECHO
        if ((l_CollisionFlags & CollisionFlags.Above) != 0 && m_VerticalSpeed > 0)
        {
            m_VerticalSpeed = 0;
        }

        // AGACHARSE
        if (Keyboard.current[m_CrouchKeyControl].wasPressedThisFrame && m_OnGround)
        {
            m_Animator.SetTrigger("Crouching");
        }

        if (Keyboard.current[m_CrouchKeyControl].isPressed && m_OnGround)
        {
            m_Animator.SetBool("Crouched", true);
        }
        else
        {
            m_Animator.SetBool("Crouched", false);
        }

        // CAÍDA
        if (m_VerticalSpeed < 0)
        {
            m_Animator.SetTrigger("Falling");
        }

        // ANIMACIÓN DE SUELO
        m_Animator.SetBool("Grounded", m_OnGround);

        if (m_Life <= 0)
        {
            gameController.GameOverUI();
        }
        m_PunchCooldown += Time.deltaTime;
        if (m_PunchCooldown>=2)
        {
            m_PunchId = -1;
        }

        if (m_JumpComboTimer > 2)
        {
            m_JumpCount = 0;
        }
        if (m_OnGround)
        {
            m_JumpComboTimer += Time.deltaTime;
        }
        Debug.Log(m_JumpComboTimer);
    }


    private void OnCollisionEnter(Collision collision)
    {

    }

    private void Punch()
    {
        SetIsPunching(true);
       

        if (m_PunchCooldown < 2)
        {
            m_PunchId = (m_PunchId + 1) % 3;
            
        }
        else
        {
            m_PunchId = -1;
        }

        m_LastPunchInitTime = Time.time;

        Debug.Log("Punch ID actual: " + m_PunchId);

        m_Animator.SetInteger("Punch Id", m_PunchId);
        m_Animator.SetTrigger("Punch");

        if (m_PunchId == 0)
        {
            m_RightHandCollider.SetActive(true);
        }
        else if (m_PunchId == 1)
        {
            m_LeftHandCollider.SetActive(true);
        }
        else 
        {
            m_KickCollider.SetActive(true);
        }

        m_PunchCooldown = 0;

    }

    public void SetIsPunching(bool isPunching)
    {
        m_IsPunching = isPunching;
    }

    private bool CanPunch()
    {
        return !m_IsPunching;
    }

    void UpdatePunch()
    {
        m_PunchCooldown += Time.deltaTime;

        if (Mouse.current.leftButton.wasPressedThisFrame && CanPunch())
        {
            m_PunchCooldown = 0;
            Punch();
        }

        if (m_PunchCooldown > 1)
        {
            SetIsPunching(false);
        }
    }


    public void RestartGame()
    {
        m_CharacterController.enabled = false;

        transform.position = m_StartPosition;
        transform.rotation = m_StartRotation;

        m_Life = m_MaxLife;
        m_VerticalSpeed = 0f;
        m_OnGround = false;
        Debug.Log("Reset");
        m_IsPunching = false;
        m_PunchId = -1;

        m_LastPunchInitTime = 0;

        m_CharacterController.enabled = true;
    }



    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Elevator") && other == m_AttachedPlatform)
        {
            DetachPlatform();
        }

       
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (Mathf.Abs(hit.normal.y) < 0.2f)
        {
            m_IsTouchingWall = true;
            m_WallNormal = hit.normal;
        }
        if (hit.collider.CompareTag("Bridge"))
        {
            hit.rigidbody.AddForceAtPosition(-hit.normal * m_BridgeForce, hit.point);
        }
        else if (hit.collider.CompareTag("Goomba"))
        {
            if (CanKillWithFeet(hit.point))
            {
                hit.collider.GetComponent<GoombaEnemy>().Kill();
                JumpOverEnemy();
            }
        }
    }

    void JumpOverEnemy()
    {
        m_VerticalSpeed = m_KillEnemyJumpSpeed;
    }

    bool CanKillWithFeet(Vector3 Point)
    {
        Vector3 l_Directiom = m_CenterMario.position - Point;

        l_Directiom.Normalize();

        float l_DotAngle = Vector3.Dot(l_Directiom, Vector3.up);

        return m_VerticalSpeed < 0.0f &&
               l_DotAngle > Mathf.Cos(m_MaxAngleToKillWithFeet * Mathf.Deg2Rad);
    }

    bool CanAttachToPlatform(Collider _Collider)
    {
        float l_DotAngle = Vector3.Dot(_Collider.transform.up, Vector3.up);

        return l_DotAngle > Mathf.Cos(m_PlatformMaxAngle * Mathf.Deg2Rad);
    }

    void AttachPlatform(Collider _Collider)
    {
        m_AttachedPlatform = _Collider;
        transform.SetParent(m_AttachedPlatform.transform);
    }

    void UpdateAttachedPlatform()
    {
        if (m_AttachedPlatform != null)
        {
            Vector3 l_Euler = transform.rotation.eulerAngles;

            l_Euler.x = 0;
            l_Euler.z = 0;

            transform.rotation = Quaternion.Euler(l_Euler);
            transform.SetParent(null);
        }
    }

    void DetachPlatform()
    {
        m_AttachedPlatform = null;

        Vector3 l_Euler = transform.rotation.eulerAngles;

        l_Euler.x = 0;
        l_Euler.z = 0;

        transform.rotation = Quaternion.Euler(l_Euler);
        transform.SetParent(null);
    }

    public void SetCheckpoint(Transform checkpoint)
    {
        m_StartPosition = checkpoint.position;
        m_StartRotation = checkpoint.rotation;
    }
    void LateUpdate()
    {
        UpdateAttachedPlatform();
    }
}


using UnityEngine;

public class GoombaEnemy : MonoBehaviour
{
    [Header("Damage")]
    public int l_Damage = 1;
    public float l_AttackCooldown = 1f;
    public float l_Cooldown = 0f;

    [Header("Detection")]
    public float l_DetectionRange = 8f;

    [Header("Walking")]
    public float l_WalkSpeed = 2f;
    public float l_DirectionChangeTime = 3f;
    public float l_RotationSpeed = 10f;

    [Header("Prepare Attack")]
    public float l_TimeUntilAttack = 2f;
    public int l_NumberOfHops = 2;
    public float l_HopForce = 3f;
    public float l_HopInterval = 0.5f;

    [Header("Charge")]
    public float l_ChargeSpeed = 10f;
    public float l_StopDistance = 1f;
    public float l_CooldownAfterAttack = 2f;

    [Header("References")]
    public Animator m_Animator;

    MarioController player;
    Rigidbody m_Rigidbody;
    Collider m_Collider;

    enum GoombaStates
    {
        Wander,
        PrepareAttack,
        Attack
    }

    GoombaStates m_CurrentState = GoombaStates.Wander;

    Vector3 m_TargetPosition;
    Vector3 m_MoveDirection;
    Vector3 m_WalkDirection;

    float m_AttackTimer = 0f;
    float m_DetectionCooldown = 0f;
    float m_DirectionTimer = 0f;
    float m_HopTimer = 0f;

    int m_HopsDone = 0;

    bool m_JumpRequested = false;
    bool m_IsJumping = false;
    bool m_IsGrounded = false;

    private void Start()
    {
        player = FindFirstObjectByType<MarioController>();

        m_Rigidbody = GetComponent<Rigidbody>();
        m_Collider = GetComponent<Collider>();

        if (m_Animator == null)
            m_Animator = GetComponent<Animator>();

        ChangeWalkDirection();
    }

    private void Update()
    {
        l_Cooldown += Time.deltaTime;

        if (player == null)
            return;

        switch (m_CurrentState)
        {
            case GoombaStates.Wander:
                Wander();
                break;

            case GoombaStates.PrepareAttack:
                PrepareAttack();
                break;

            case GoombaStates.Attack:
                Attack();
                break;
        }
    }

    private void FixedUpdate()
    {
        if (m_Rigidbody == null)
            return;

        Vector3 l_Direction = Vector3.zero;
        float l_Speed = 0f;

        if (m_CurrentState == GoombaStates.Wander)
        {
            l_Direction = GetGroundDirection(m_WalkDirection);
            l_Speed = l_WalkSpeed;
        }
        else if (m_CurrentState == GoombaStates.Attack)
        {
            l_Direction = GetGroundDirection(m_MoveDirection);
            l_Speed = l_ChargeSpeed;
        }

        Vector3 l_Velocity = m_Rigidbody.linearVelocity;

        l_Velocity.x = l_Direction.x * l_Speed;
        l_Velocity.z = l_Direction.z * l_Speed;

        if (m_JumpRequested)
        {
            l_Velocity.y = l_HopForce;
            m_JumpRequested = false;
        }

        m_Rigidbody.linearVelocity = l_Velocity;

        if (l_Direction != Vector3.zero &&
            m_CurrentState != GoombaStates.PrepareAttack)
        {
            RotateTowards(l_Direction);
        }
    }

    private void Wander()
    {
        m_DirectionTimer += Time.deltaTime;

        if (m_DirectionTimer >= l_DirectionChangeTime)
        {
            ChangeWalkDirection();
        }

        float l_Distance = Vector3.Distance(transform.position, player.transform.position);

        if (l_Distance <= l_DetectionRange)
        {
            m_TargetPosition = player.transform.position;

            m_CurrentState = GoombaStates.PrepareAttack;

            m_AttackTimer = 0f;
            m_HopTimer = 0f;
            m_HopsDone = 0;

            m_JumpRequested = false;
            m_IsJumping = false;

            Vector3 l_Velocity = m_Rigidbody.linearVelocity;
            l_Velocity.x = 0f;
            l_Velocity.z = 0f;
            m_Rigidbody.linearVelocity = l_Velocity;

            Vector3 l_Direction =player.transform.position - transform.position;

            l_Direction.y = 0f;

            RotateTowards(l_Direction);

            if (m_Animator != null)
                m_Animator.SetTrigger("PrepareAttack");
        }
    }

    private void PrepareAttack()
    {
        m_AttackTimer += Time.deltaTime;
        m_HopTimer += Time.deltaTime;

        Vector3 l_Direction =
            player.transform.position - transform.position;

        l_Direction.y = 0f;

        if (l_Direction != Vector3.zero)
            RotateTowards(l_Direction);

        if (m_IsJumping && m_IsGrounded)
        {
            m_IsJumping = false;
        }

        if (m_HopsDone < l_NumberOfHops &&!m_IsJumping && m_HopTimer >= l_HopInterval && m_IsGrounded)
        {
            m_JumpRequested = true;
            m_IsJumping = true;

            m_HopsDone++;
            m_HopTimer = 0f;
            m_IsGrounded = false;
        }

        if (m_AttackTimer >= l_TimeUntilAttack &&
            m_HopsDone >= l_NumberOfHops &&
            !m_IsJumping &&
            m_IsGrounded)
        {
            Vector3 l_AttackDirection = player.transform.position - transform.position;

            l_AttackDirection.y = 0f;

            m_MoveDirection = l_AttackDirection.normalized;
            m_TargetPosition = player.transform.position;

            m_CurrentState = GoombaStates.Attack;

            if (m_Animator != null)
                m_Animator.SetTrigger("Attack");
        }
    }

    private void Attack()
    {
        Vector3 l_Difference = m_TargetPosition - transform.position;

        l_Difference.y = 0f;

        if (l_Difference.magnitude <= l_StopDistance)
        {
            StopAttack();
        }
    }

    private void StopAttack()
    {
        m_CurrentState = GoombaStates.Wander;

        m_DetectionCooldown = 0f;
        m_DirectionTimer = 0f;

        ChangeWalkDirection();

        Vector3 l_Velocity = m_Rigidbody.linearVelocity;
        l_Velocity.x = 0f;
        l_Velocity.z = 0f;

        m_Rigidbody.linearVelocity = l_Velocity;

    }

    private void ChangeWalkDirection()
    {
        Vector2 l_RandomDirection =Random.insideUnitCircle.normalized;

        m_WalkDirection = new Vector3(l_RandomDirection.x, 0f, l_RandomDirection.y);

        m_DirectionTimer = 0f;
    }

    private void RotateTowards(Vector3 direction)
    {
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion l_Rotation =Quaternion.LookRotation(direction);

        m_Rigidbody.MoveRotation(Quaternion.Slerp(m_Rigidbody.rotation,l_Rotation, l_RotationSpeed * Time.fixedDeltaTime));
    }

    private Vector3 GetGroundDirection(Vector3 direction)
    {
        Vector3 l_Origin = transform.position + Vector3.up * 0.5f;

        if (Physics.Raycast(l_Origin, Vector3.down, out RaycastHit l_Hit, 2f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            direction = Vector3.ProjectOnPlane(
                direction,
                l_Hit.normal
            ).normalized;
        }

        return direction;
    }

    private void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint l_Contact in collision.contacts)
        {
            if (l_Contact.normal.y > 0.5f)
            {
                m_IsGrounded = true;
                return;
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        m_IsGrounded = false;
    }

    public void Kill()
    {
        gameObject.SetActive(false);
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        MarioController l_Player = other.GetComponent<MarioController>();

        if (l_Player == null)
            l_Player = other.GetComponentInParent<MarioController>();

        if (l_Player != null &&
            l_Cooldown >= l_AttackCooldown)
        {
            l_Player.m_Life -= l_Damage;
            l_Cooldown = 0f;
            l_Player.m_Animator.SetTrigger("Hit");
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (m_CurrentState == GoombaStates.Attack)
        {
            if (collision.gameObject.CompareTag("Player"))
                return;

            StopAttack();
        }
        else if (m_CurrentState == GoombaStates.Wander)
        {
            ChangeWalkDirection();
        }
    }

  
}

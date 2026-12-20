
using UnityEngine;

public class GoombaEnemy : MonoBehaviour
{
    public int m_Damage = 1;
    public float m_AttackCooldown = 1f;
    public float m_Cooldown = 0f;

    public float m_DetectionRange = 8f;

    public float m_WalkSpeed = 2f;
    public float m_DirectionChangeTime = 3f;
    public float m_RotationSpeed = 10f;

    public float m_TimeUntilAttack = 2f;
    public int m_NumberOfHops = 2;
    public float m_HopForce = 3f;
    public float m_HopInterval = 0.5f;

    public float m_ChargeSpeed = 10f;
    public float m_StopDistance = 1f;
    public float m_CooldownAfterAttack = 2f;

    public float m_KnockbackForce = 10f;
    public float m_KnockbackUpForce = 3f;
    public float m_KnockbackDuration = 0.3f;
    public Animator l_Animator;

    MarioController player;
    Rigidbody l_Rigidbody;
    Collider l_Collider;

    enum GoombaStates
    {
        Wander,
        PrepareAttack,
        Attack
    }

    GoombaStates l_CurrentState = GoombaStates.Wander;

    Vector3 l_TargetPosition;
    Vector3 l_MoveDirection;
    Vector3 l_WalkDirection;

    float l_AttackTimer = 0f;
    float l_DetectionCooldown = 0f;
    float l_DirectionTimer = 0f;
    float l_HopTimer = 0f;

    float l_KnockbackTimer = 0f;

    int l_HopsDone = 0;

    bool l_JumpRequested = false;
    bool l_IsJumping = false;
    bool l_IsGrounded = false;
    bool l_IsKnockedBack = false;

    private void Start()
    {
        player = FindFirstObjectByType<MarioController>();

        l_Rigidbody = GetComponent<Rigidbody>();
        l_Collider = GetComponent<Collider>();

        if (l_Animator == null)
            l_Animator = GetComponent<Animator>();

        ChangeWalkDirection();
    }

    private void Update()
    {
        m_Cooldown += Time.deltaTime;

        if (player == null)
            return;

        if (l_IsKnockedBack)
        {
            l_KnockbackTimer -= Time.deltaTime;

            if (l_KnockbackTimer <= 0f)
            {
                l_IsKnockedBack = false;
                StopAttack();
            }

            return;
        }

        switch (l_CurrentState)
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
        if (l_Rigidbody == null)
            return;

        if (l_IsKnockedBack)
            return;

        Vector3 l_Direction = Vector3.zero;
        float l_Speed = 0f;

        if (l_CurrentState == GoombaStates.Wander)
        {
            l_Direction = GetGroundDirection(l_WalkDirection);
            l_Speed = m_WalkSpeed;
        }
        else if (l_CurrentState == GoombaStates.Attack)
        {
            l_Direction = GetGroundDirection(l_MoveDirection);
            l_Speed = m_ChargeSpeed;
        }

        Vector3 l_Velocity = l_Rigidbody.linearVelocity;

        l_Velocity.x = l_Direction.x * l_Speed;
        l_Velocity.z = l_Direction.z * l_Speed;

        if (l_JumpRequested)
        {
            l_Velocity.y = m_HopForce;
            l_JumpRequested = false;
        }

        l_Rigidbody.linearVelocity = l_Velocity;

        if (l_Direction != Vector3.zero &&
            l_CurrentState != GoombaStates.PrepareAttack)
        {
            RotateTowards(l_Direction);
        }
    }

    private void Wander()
    {
        l_DirectionTimer += Time.deltaTime;

        if (l_DirectionTimer >= m_DirectionChangeTime)
        {
            ChangeWalkDirection();
        }

        float l_Distance = Vector3.Distance(transform.position, player.transform.position);

        if (l_Distance <= m_DetectionRange)
        {
            l_TargetPosition = player.transform.position;

            l_CurrentState = GoombaStates.PrepareAttack;

            l_AttackTimer = 0f;
            l_HopTimer = 0f;
            l_HopsDone = 0;

            l_JumpRequested = false;
            l_IsJumping = false;

            Vector3 l_Velocity = l_Rigidbody.linearVelocity;
            l_Velocity.x = 0f;
            l_Velocity.z = 0f;
            l_Rigidbody.linearVelocity = l_Velocity;

            Vector3 l_Direction = player.transform.position - transform.position;

            l_Direction.y = 0f;

            RotateTowards(l_Direction);

            if (l_Animator != null)
                l_Animator.SetTrigger("PrepareAttack");
        }
    }

    private void PrepareAttack()
    {
        l_AttackTimer += Time.deltaTime;
        l_HopTimer += Time.deltaTime;

        Vector3 l_Direction = player.transform.position - transform.position;

        l_Direction.y = 0f;

        if (l_Direction != Vector3.zero)
            RotateTowards(l_Direction);

        if (l_IsJumping && l_IsGrounded)
        {
            l_IsJumping = false;
        }

        if (l_HopsDone < m_NumberOfHops &&
            !l_IsJumping &&
            l_HopTimer >= m_HopInterval &&
            l_IsGrounded)
        {
            l_JumpRequested = true;
            l_IsJumping = true;

            l_HopsDone++;
            l_HopTimer = 0f;
            l_IsGrounded = false;
        }

        if (l_AttackTimer >= m_TimeUntilAttack &&
            l_HopsDone >= m_NumberOfHops &&
            !l_IsJumping &&
            l_IsGrounded)
        {
            Vector3 l_AttackDirection = player.transform.position - transform.position;

            l_AttackDirection.y = 0f;

            l_MoveDirection = l_AttackDirection.normalized;
            l_TargetPosition = player.transform.position;

            l_CurrentState = GoombaStates.Attack;

            if (l_Animator != null)
                l_Animator.SetTrigger("Attack");
        }
    }

    private void Attack()
    {
        Vector3 l_Difference = l_TargetPosition - transform.position;

        l_Difference.y = 0f;

        if (l_Difference.magnitude <= m_StopDistance)
        {
            StopAttack();
        }
    }

    private void StopAttack()
    {
        l_CurrentState = GoombaStates.Wander;

        l_DetectionCooldown = 0f;
        l_DirectionTimer = 0f;

        ChangeWalkDirection();

        Vector3 l_Velocity = l_Rigidbody.linearVelocity;
        l_Velocity.x = 0f;
        l_Velocity.z = 0f;

        l_Rigidbody.linearVelocity = l_Velocity;
    }

    private void ChangeWalkDirection()
    {
        Vector2 l_RandomDirection = Random.insideUnitCircle.normalized;

        l_WalkDirection = new Vector3(l_RandomDirection.x, 0f, l_RandomDirection.y);

        l_DirectionTimer = 0f;
    }

    private void RotateTowards(Vector3 direction)
    {
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion l_Rotation = Quaternion.LookRotation(direction);

        l_Rigidbody.MoveRotation(Quaternion.Slerp(l_Rigidbody.rotation, l_Rotation, m_RotationSpeed * Time.fixedDeltaTime));
    }

    private Vector3 GetGroundDirection(Vector3 direction)
    {
        Vector3 l_Origin = transform.position + Vector3.up * 0.5f;

        if (Physics.Raycast(l_Origin, Vector3.down, out RaycastHit l_Hit, 2f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            direction = Vector3.ProjectOnPlane(direction, l_Hit.normal).normalized;
        }

        return direction;
    }

    private void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint l_Contact in collision.contacts)
        {
            if (l_Contact.normal.y > 0.5f)
            {
                l_IsGrounded = true;
                return;
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        l_IsGrounded = false;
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

        if (l_Player != null && m_Cooldown >= m_AttackCooldown &&!l_IsKnockedBack)
        {
            Vector3 l_Direction = l_Player.transform.position - transform.position;

            l_Direction.y = 0f;

            if (l_Direction.sqrMagnitude < 0.001f)
                l_Direction = transform.forward;

            l_Direction.Normalize();

            l_Player.ReceiveKnockback(l_Direction);

            Vector3 l_GoombaVelocity = -l_Direction * m_KnockbackForce;

            l_GoombaVelocity.y = m_KnockbackUpForce;

            l_Rigidbody.linearVelocity = l_GoombaVelocity;

            l_IsKnockedBack = true;
            l_KnockbackTimer = m_KnockbackDuration;
            l_Player.m_Life -= m_Damage;

            m_Cooldown = 0f;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (l_IsKnockedBack)
            return;

        if (l_CurrentState == GoombaStates.Attack)
        {
            if (collision.gameObject.CompareTag("Player"))
                return;

            StopAttack();
        }
        else if (l_CurrentState == GoombaStates.Wander)
        {
            ChangeWalkDirection();
        }
    }
}

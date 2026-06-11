using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyLogic : MonoBehaviour
{
    [Header("Enemy Setting")]
    public float hitPoints = 100f;
    public float turnSpeed = 15f;
    public Transform target;
    public float ChaseRange;
    public float MaxWanderDistance = 15f;

    [Header("Combat Settings")]
    public float AttackRange = 2.5f;

    private NavMeshAgent agent;
    private float DistancetoTarget;
    private float DistancetoDefault;
    private Animator anim;
    Vector3 DefaultPosition;

    [Header("Enemy SFX")]
    public AudioClip GethitAudio;
    public AudioClip StepAudio;
    public AudioClip AttackSwingAudio;
    public AudioClip AttackConnectAudio;
    public AudioClip DeathAudio;
    AudioSource EnemyAudio;

    [Header("Enemy VFX")]
    public ParticleSystem SlashEffect;

    // === STUN SYSTEM ===
    [HideInInspector] 
    public bool isStunned = false;

    // === TOUCH DAMAGE ===
    private bool touchCooldown = false;
    public float touchCooldownTime = 1f;

    private void Start()
    {
        target = FindObjectOfType<PlayerLogic>().transform;
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();
        EnemyAudio = GetComponent<AudioSource>();

        if (EnemyAudio == null)
        {
            EnemyAudio = gameObject.AddComponent<AudioSource>();
            EnemyAudio.playOnAwake = false;
        }

        DefaultPosition = transform.position;
    }

    private void Update()
    {
        // =======================
        //   🧊 STUN MODE ACTIVE
        // =======================
        if (isStunned)
        {
            if (agent != null) agent.isStopped = true;

            if (anim != null)
            {
                anim.SetBool("Run", false);
                anim.SetBool("Attack", false);
            }

            return; // stop semua AI
        }

        // Normal AI
        if (target == null) return;

        DistancetoTarget = Vector3.Distance(target.position, transform.position);
        DistancetoDefault = Vector3.Distance(DefaultPosition, transform.position);

        if (EnemyAutoDeath()) return;

        if (hitPoints > 0)
        {
            if (DistancetoTarget <= ChaseRange)
            {
                FaceTarget(target.position);

                if (DistancetoTarget > agent.stoppingDistance + 2f)
                {
                    ChaseTarget();
                    SlashEffect.Stop();
                }
                else if (DistancetoTarget <= agent.stoppingDistance)
                {
                    Attack();
                }
            }
            else if (DistancetoTarget >= ChaseRange * 2)
            {
                agent.SetDestination(DefaultPosition);
                FaceTarget(DefaultPosition);

                if (DistancetoDefault <= agent.stoppingDistance)
                {
                    anim.SetBool("Run", false);
                    anim.SetBool("Attack", false);
                }
            }
        }
        else
        {
            anim.SetBool("Death", true);
            agent.isStopped = true;
        }
    }

    private bool EnemyAutoDeath()
    {
        if (DistancetoDefault >= MaxWanderDistance && hitPoints > 0)
        {
            hitPoints = 0;
            anim.SetBool("Death", true);
            agent.isStopped = true;

            if (EnemyAudio && DeathAudio)
            {
                EnemyAudio.PlayOneShot(DeathAudio);
            }

            Destroy(gameObject, 3f);
            return true;
        }

        return false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !touchCooldown)
        {
            PlayerLogic player = other.GetComponent<PlayerLogic>();
            if (player != null)
            {
                player.AddSinPoints(8);
            }

            StartCoroutine(TouchCooldownTimer());
        }
    }

    private IEnumerator TouchCooldownTimer()
    {
        touchCooldown = true;
        yield return new WaitForSeconds(touchCooldownTime);
        touchCooldown = false;
    }

    public void Attack()
    {
        anim.SetBool("Run", false);
        anim.SetBool("Attack", true);
    }

    public void ChaseTarget()
    {
        agent.SetDestination(target.position);
        anim.SetBool("Run", true);
        anim.SetBool("Attack", false);
    }

    private void FaceTarget(Vector3 destination)
    {
        Vector3 direction = (destination - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * turnSpeed);
    }

    // === Animation Events ===
    public void Step()
    {
        if (EnemyAudio && StepAudio)
            EnemyAudio.PlayOneShot(StepAudio);
    }

    public void SlashEffectToggleOn()
    {
        if (SlashEffect != null)
            SlashEffect.Play();
    }

    public void AttackSwing()
    {
        if (EnemyAudio && AttackSwingAudio)
            EnemyAudio.PlayOneShot(AttackSwingAudio);
    }

    public void HitConnect()
    {
        if (EnemyAudio && AttackConnectAudio)
            EnemyAudio.PlayOneShot(AttackConnectAudio);

        if (target != null && DistancetoTarget <= AttackRange)
        {
            PlayerLogic player = target.GetComponent<PlayerLogic>();
            if (player != null)
                player.OnHitByEnemy(15);
        }
    }

    public void TakeDamage(float damage)
    {
        hitPoints -= damage;
        anim.SetTrigger("GetHit");

        if (hitPoints <= 0)
        {
            hitPoints = 0;
            anim.SetBool("Death", true);
            agent.isStopped = true;

            if (EnemyAudio && DeathAudio)
                EnemyAudio.PlayOneShot(DeathAudio);

            Destroy(gameObject, 3f);
        }
    }
}

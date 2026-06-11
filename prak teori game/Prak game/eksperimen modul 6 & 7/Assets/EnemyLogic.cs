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


    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();
        EnemyAudio = GetComponent<AudioSource>();

        if (EnemyAudio == null)
        {
            EnemyAudio = gameObject.AddComponent<AudioSource>();
            EnemyAudio.playOnAwake = false;
        }

        if (anim == null)
        {
            Debug.LogError("Animator tidak ditemukan! Pastikan Enemy memiliki Animator di child-nya.");
        }

        DefaultPosition = transform.position;
    }

    private void Update()
    {
        if (target == null) return;

        DistancetoTarget = Vector3.Distance(target.position, transform.position);
        DistancetoDefault = Vector3.Distance(DefaultPosition, transform.position);

        if (hitPoints > 0)
        {
            if (DistancetoTarget <= ChaseRange && hitPoints !=0)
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
                // Kembali ke posisi semula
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
            // Musuh mati
            anim.SetBool("Death", true);
            agent.isStopped = true;
        }
    }

    // 🔹 Logika Menyerang Player
    public void Attack()
    {
        anim.SetBool("Run", false);
        anim.SetBool("Attack", true);
    }

    // 🔹 Logika Mengejar Player
    public void ChaseTarget()
    {
        agent.SetDestination(target.position);
        anim.SetBool("Run", true);
        anim.SetBool("Attack", false);
    }

    // 🔹 Rotasi menghadap target
    private void FaceTarget(Vector3 destination)
    {
        Vector3 direction = (destination - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * turnSpeed);
    }

    // 🔹 Animasi Event — Efek Langkah Kaki
    public void Step()
    {
        Debug.Log("Enemy Step");
        if (EnemyAudio != null && StepAudio != null)
        {
            EnemyAudio.clip = StepAudio;
            EnemyAudio.Play();
        }
    }

    // 🔹 Animasi Event — Efek Slash (Visual)
    public void SlashEffectToggleOn()
    {
        SlashEffect.Play();
    }

    // 🔹 Animasi Event — Suara Ayunan Serangan
    public void AttackSwing()
    {
        if (EnemyAudio != null && AttackSwingAudio != null)
        {
            EnemyAudio.clip = AttackSwingAudio;
            EnemyAudio.Play();
        }
    }

    // 🔹 Animasi Event — Saat Serangan Mengenai Target
    public void HitConnect()
    {
        if (EnemyAudio != null && AttackConnectAudio != null)
        {
            EnemyAudio.clip = AttackConnectAudio;
            EnemyAudio.Play();
        }

        if (target != null && DistancetoTarget <= agent.stoppingDistance)
        {
            // Kurangi darah player
            PlayerLogic player = target.GetComponent<PlayerLogic>();
            if (player != null)
            {
                player.PlayerGetHit(50f);
            }
        }
    }

    // 🔹 Fungsi Musuh Menerima Damage
    public void TakeDamage(float damage)
    {
        hitPoints -= damage;
        anim.SetTrigger("GetHit");
        
        if (EnemyAudio != null && GethitAudio != null)
        {
            EnemyAudio.clip = GethitAudio;
            EnemyAudio.Play();
        }

        if (hitPoints <= 0)
        {
            hitPoints = 0;
            if (EnemyAudio != null && DeathAudio != null)
            {
                EnemyAudio.clip = DeathAudio;
                EnemyAudio.Play();
            }

            anim.SetBool("Death", true);
            agent.isStopped = true;
            Destroy(gameObject, 3f); // Hapus musuh setelah 3 detik
        }
    }

    // 🔹 Visualisasi di Scene View
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, ChaseRange);
    }
}
    
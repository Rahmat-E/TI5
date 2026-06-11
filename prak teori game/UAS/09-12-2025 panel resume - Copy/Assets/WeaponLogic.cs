using UnityEngine;

public class WeaponLogic : MonoBehaviour
{
    [SerializeField] private Camera ShootCamera;
    [SerializeField] private float range = 1000f;
    public ParticleSystem MuzzleFlash;
    public GameObject HitEffect;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (MuzzleFlash != null) MuzzleFlash.Play();
            Shoot();
        }
    }

    private void Shoot()
    {
        RaycastHit hit;
        if (Physics.Raycast(ShootCamera.transform.position, ShootCamera.transform.forward, out hit, range))
        {
            CreateHitImpact(hit);
            Debug.Log("I hit this thing: " + hit.transform.name);

            if (hit.transform.CompareTag("Enemy"))
            {
                EnemyLogic target = hit.transform.GetComponent<EnemyLogic>();
                if (target != null)
                {
                    target.TakeDamage(50);
                }
            }
        }else{
            return;
        }
    }

    private void CreateHitImpact(RaycastHit hit)
    {
        if (HitEffect == null) return;

        GameObject impact = Instantiate(HitEffect, hit.point, Quaternion.LookRotation(hit.normal));
        Destroy(impact, 1f);
    }
}

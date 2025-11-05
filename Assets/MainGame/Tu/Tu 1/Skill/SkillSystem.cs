using System;
using System.Collections;
using UnityEngine;

public class SkillSystem : MonoBehaviour
{
    private CharacterController2D characterController2D;
    private SkillPath skillPath;

    [Header("Thunder")]
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float distance = 6f;
    [SerializeField] private RainManager rainManager;
    private Vector2 dir;

    [Header("Cooldowns (seconds)")]
    [SerializeField] private float earthCooldown = 2.0f;
    [SerializeField] private float thunderCooldown = 1.5f;
    [SerializeField] private float rainCooldown = 8.0f;

    private float nextEarthReadyTime;
    private float nextThunderReadyTime;
    private float nextRainReadyTime;
    [SerializeField] private UICooldownRadial earthCooldownUI;
    [SerializeField] private UICooldownRadial thunderCooldownUI;
    [SerializeField] private UICooldownRadial rainCooldownUI;

    private void Awake()
    {
        skillPath = GetComponentInChildren<SkillPath>();
        characterController2D = transform.parent.GetComponent<CharacterController2D>();
    }

    private void Update()
    {
        // 1) Luôn tính dir trước khi dùng
        dir = characterController2D.FacingDir == 1 ? Vector2.right : Vector2.left;

        if (InputManager.Instance.Skill_1 && Time.time >= nextEarthReadyTime)
        {
            skillPath.Spawn(characterController2D.FacingDir);
            nextEarthReadyTime = Time.time + earthCooldown;
            if (earthCooldownUI) earthCooldownUI.Begin(earthCooldown);
            HieuSoundManager.PlaySound(SoundTypes.Earth, HieuSoundManager.SfxVolume);
        }

        if (InputManager.Instance.Skill_2 && Time.time >= nextThunderReadyTime)
        {
            ThunderSkill(dir);
            nextThunderReadyTime = Time.time + thunderCooldown;
            if (thunderCooldownUI) thunderCooldownUI.Begin(thunderCooldown);
            if (thunderCooldownUI) thunderCooldownUI.Begin(thunderCooldown);
            HieuSoundManager.PlaySound(SoundTypes.Thunder, HieuSoundManager.SfxVolume);
        }
        if (InputManager.Instance.Skill_3 && Time.time >= nextRainReadyTime)
        {
            RainSkill();
            nextRainReadyTime = Time.time + rainCooldown;
            if (rainCooldownUI) rainCooldownUI.Begin(rainCooldown);
            HieuSoundManager.PlaySound(SoundTypes.Rain, HieuSoundManager.SfxVolume);
        }

    }

    private void RainSkill()
    {
        StartCoroutine(SpawnRain());
    }

    private IEnumerator SpawnRain()
    {
        rainManager.StartRain();
        yield return new WaitForSeconds(5f);
        rainManager.StopRain();
    }

    private void ThunderSkill(Vector2 dir)
    {
        // 3) Dùng cùng một origin cho cả ray lẫn gizmo
        Vector2 origin = (Vector2)transform.parent.position;

        // 4) Đảm bảo dir là vector đơn vị
        if (dir.sqrMagnitude < 0.0001f) dir = Vector2.right;

        RaycastHit2D hit = Physics2D.Raycast(origin, -dir, distance, enemyLayer);

        // (Tuỳ chọn) trực quan hoá bằng Debug ray
        Debug.DrawRay(origin, dir * distance, Color.yellow, 0.25f);

        if (hit.collider != null)
        {
            Debug.Log($"Chạm vào: {hit.collider.name} | Điểm: {hit.point} | Khoảng cách: {hit.distance}");

            Vector3 pos = new Vector3(hit.transform.position.x, hit.transform.position.y + 0.8f, 0f);
            //Transform thunder = Instantiate(thunderPrefab, pos, Quaternion.identity);
            //Destroy(thunder.gameObject, 0.8f);
            ThunderBallSkill thunderBallSkill = SpawnManager.Instance.ProjectileSpawn.Spawn(Const.THUNDERBALLSKILL,pos,Quaternion.identity) as ThunderBallSkill;
            StartCoroutine(DeSpawn(thunderBallSkill, 0.8f));
        }
        else
        {
            Debug.Log("Không có va chạm nào!");
        }
    }

    private IEnumerator DeSpawn(ThunderBallSkill thunderBallSkill, float time)
    {
        yield return new WaitForSeconds(time);
        thunderBallSkill.DeSpawn.DeSpawn();
    }

    private void OnDrawGizmos()
    {
        if (transform?.parent == null) return;
        Gizmos.color = Color.yellow;
        Vector3 origin = transform.parent.position;
        Gizmos.DrawLine(origin, origin + -(Vector3)dir * distance);
    }
}

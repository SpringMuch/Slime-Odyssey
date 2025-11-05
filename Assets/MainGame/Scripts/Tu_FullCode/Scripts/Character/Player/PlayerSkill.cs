using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSkill : MonoBehaviour
{
    private PlayerCtrl playerCtrl;
    [SerializeField] private DamageType damageType = DamageType.player;
    //[SerializeField] private float rainSkillCoolDown = 5f;
    [SerializeField] private float buffSkillCoolDown = 1.5f;
    [SerializeField] private GameObject ffxBuff;

    //skill
    private ShootChange shootChange;
    //get
    public PlayerCtrl PlayerCtrl => playerCtrl;

    private void Awake()
    {
        playerCtrl = transform.parent.GetComponent<PlayerCtrl>();
    }
    void Start()
    {
        shootChange = new ShootChange(new WaterShoot(damageType));
        ffxBuff.gameObject.SetActive(false);
    }
    void Update()
    {
        if (InputManager.Instance.Skill_1)
        {
            shootChange.Shooting(transform);
        }
        if (InputManager.Instance.Skill_2)
        {
            //StartCoroutine(RainSkill());
        }
        if (InputManager.Instance.Skill_3)
        {
            StartCoroutine(BuffSkill());
        }
    }
    //private IEnumerator RainSkill()
    //{
    //    RainManager.Instance.StartRain();
    //    yield return new WaitForSeconds(rainSkillCoolDown);
    //    RainManager.Instance.StopRain();
    //}
    private IEnumerator BuffSkill()
    {
        BuffStart();
        yield return new WaitForSeconds(buffSkillCoolDown);
        BuffEnd();
    }
    private void BuffStart()
    {
        playerCtrl.SetMoveSpeed(playerCtrl.MoveSpeed * 2);
        playerCtrl.SetJumpHeight(playerCtrl.JumpHeight * 2);
        ffxBuff.gameObject.SetActive(true);
    }
    private void BuffEnd()
    {
        playerCtrl.SetMoveSpeed(playerCtrl.MoveSpeed / 2);
        playerCtrl.SetJumpHeight(playerCtrl.JumpHeight / 2);
        ffxBuff.gameObject.SetActive(false);
    }
}

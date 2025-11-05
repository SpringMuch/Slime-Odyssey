using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManagers : Singleton<GameManagers>
{

    [SerializeField] private CharacterController2D player;
    [SerializeField] private ProjectileSpawn projectileSpawn;
    [SerializeField] private ISpawnType[] spawns;

    //get
    public CharacterController2D Player => player;
    public ProjectileSpawn ProjectileSpawn => projectileSpawn;

    protected override void Awake()
    {
        base.Awake();
    }

    private void Start()
    {
        player.PlayerHealth.OnDead += PlayerHealth_OnDead;
    }
    protected void OnDestroy()
    {
        player.PlayerHealth.OnDead -= PlayerHealth_OnDead;
    }

    private void PlayerHealth_OnDead()
    {
        Respawn.PlayerDied();
    }
}

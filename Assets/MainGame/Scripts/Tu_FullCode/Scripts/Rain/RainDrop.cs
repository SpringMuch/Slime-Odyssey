using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RainDrop : MonoBehaviour,IObjectPool
{
    [SerializeField] private RainData rainData;
    private float fallSpeed;
    private float fallAngle; // Angle of the falling rain in degrees

    private RainDeSpawn rainDeSpawn;
    private RainDamaged rainDamaged;
    public RainData RainData { get => rainData; }
    public RainDamaged RainDamaged { get => rainDamaged; }

    private void Awake() {
        rainDeSpawn = GetComponentInChildren<RainDeSpawn>();
        rainDamaged = GetComponentInChildren<RainDamaged>();
    }
    void Start()
    {
        rainDeSpawn.SetParentDespawn(this);
    }
    public string GetObjectName()
    {
        return Const.RAINDROP;
    }

    // Method to set the fall speed and angle from the RainManager
    public void SetFallSpeed(float speed, float angle)
    {
        fallSpeed = speed;
        fallAngle = angle;

        // Set the rotation of the rain drop to match the falling angle
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void Update()
    {
        // Calculate the direction based on the angle
        float angleInRadians = fallAngle * Mathf.Deg2Rad;
        Vector3 fallDirection = new Vector3(Mathf.Sin(angleInRadians), -Mathf.Cos(angleInRadians), 0).normalized;

        // Move the rain drop in the direction of the fall
        transform.Translate(fallDirection * fallSpeed * Time.deltaTime);

        // Destroy the rain drop if it goes below a certain point (e.g., y = -5)
        if (transform.position.y < -5)
        {
            rainDeSpawn.DeSpawn();
        }
    }
}

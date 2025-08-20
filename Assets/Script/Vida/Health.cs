using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float startingHealth = 10f;
    [SerializeField] private float damageCooldown = 1f; 
    private float currentHealth;
    private bool canTakeDamage = true;
    private float lastDamageTime;

    public float CurrentHealth => currentHealth;
    public float StartingHealth => startingHealth;

    private void Awake()
    {
        currentHealth = startingHealth;
    }

    private void Update()
    {
        
        if (!canTakeDamage && Time.time >= lastDamageTime + damageCooldown)
        {
            canTakeDamage = true;
        }
    }

    public void TakeDamage(float _damage)
    {
        if (!canTakeDamage)
            return;

        currentHealth = Mathf.Clamp(currentHealth - _damage, 0, startingHealth);

        canTakeDamage = false;
        lastDamageTime = Time.time;

        if (currentHealth <= 0) ;
        
           
        
    }
}

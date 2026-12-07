using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public sealed class Projectile : MonoBehaviour
{
    [Header("Projectile")]
    [SerializeField, Min(0f)] private float damage = 10f;
    [SerializeField, Min(0.01f)] private float lifetime = 5f;
    [Header("Hit")]
    [SerializeField] private bool destroyOnHit = true;
    private Rigidbody projectileRigidbody;
    private float remainingLifetime;
    private bool isTerminated;
    private ProjectilePool projectilePool;
    private IProjectileMovement movement;
    private AbilityContext ownerContext;
    public float Damage => damage;
    public float Lifetime => lifetime;
    public void SetLifetime(float value)
    {
        lifetime = Mathf.Max(0.01f, value);
        remainingLifetime = lifetime;
    }
    public void SetDamage(float value) => damage = Mathf.Max(0f, value);
    public void BindPool(ProjectilePool owner) => projectilePool = owner;
    public void BindOwner(AbilityContext context) => ownerContext = context;
    public void SetMovement(IProjectileMovement value)
    {
        movement?.End(projectileRigidbody);
        movement = value;
        movement?.Begin(projectileRigidbody);
    }
    private void Awake() => projectileRigidbody = GetComponent<Rigidbody>();
    private void OnEnable()
    {
        remainingLifetime = lifetime;
        isTerminated = false;
    }
    private void OnDisable()
    {
        movement?.End(projectileRigidbody);
        movement = null;
        ownerContext = null;
    }
    private void FixedUpdate()
    {
        if (!isTerminated) movement?.Step(projectileRigidbody, Time.fixedDeltaTime);
    }
    private void Update()
    {
        if (isTerminated) return;
        remainingLifetime -= Time.deltaTime;
        if (remainingLifetime <= 0f) Terminate();
    }
    private void OnTriggerEnter(Collider other) => TryHit(other);
    private void OnCollisionEnter(Collision collision) => TryHit(collision.collider);
    private void TryHit(Collider targetCollider)
    {
        if (isTerminated) return;
        EnemyUnit enemyUnit = targetCollider.GetComponentInParent<EnemyUnit>();
        if (enemyUnit == null || enemyUnit.IsDead) return;
        float actualDamage = enemyUnit.TakeDamage(damage);
        if (actualDamage <= 0f) return;
        ownerContext?.PublishDamageDealt(enemyUnit, actualDamage, enemyUnit.IsDead);
        Debug.Log($"投射物對 {enemyUnit.name} 造成 {actualDamage} 點傷害。", this);
        if (destroyOnHit) Terminate();
    }
    private void Terminate()
    {
        if (isTerminated) return;
        isTerminated = true;
        projectileRigidbody.linearVelocity = Vector3.zero;
        projectileRigidbody.angularVelocity = Vector3.zero;
        if (projectilePool != null) projectilePool.Recycle(this);
        else Destroy(gameObject);
    }
}

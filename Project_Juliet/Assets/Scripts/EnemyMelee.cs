using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMelee : MonoBehaviour
{
    private enum State { Idle, Lunging, Cooldown }

    [Header("Movement & Lunge")]
    [SerializeField] private float detectionRadius = 15f;
    [SerializeField] private float lungeSpeed = 18f;
    [SerializeField] private float rotationSpeed = 15f;
    [SerializeField] private float pauseAfterLunge = 1.5f;

    [SerializeField] private LayerMask obstacleMask = ~0;

    [Header("Combat")]
    [SerializeField] private float attackRadius = 1.5f;
    [SerializeField] private float attackDamage = 15f;
    [SerializeField] private float attackCooldown = 1f;

    [Header("Afterimage Effect")]
    [SerializeField] private bool enableAfterimage = true;
    [SerializeField] private float afterimageSpawnInterval = 0.05f;
    [SerializeField] private float afterimageLifetime = 0.25f;
    [SerializeField] private Color afterimageColor = new Color(0.5f, 0.8f, 1f, 0.5f);

    private StatusEffects status;
    private Rigidbody rb;
    private Transform playerTarget;

    private State currentState = State.Idle;
    private Vector3 lungeTargetPos;
    private float stateTimer;
    private float nextAttackTime;
    private float nextAfterimageTime;
    private bool hasDealtLungeDamage;

    private MeshFilter[] meshFilters;

    private bool Stunned => status != null && status.IsStunned;
    private float SpeedMulti => status != null ? status.SpeedMulti : 1f;

    private readonly List<(GameObject ghost, Material mat)> activeAfterimages = new();

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.freezeRotation = true;
            rb.isKinematic = true;
        }

        status = GetComponent<StatusEffects>();
        meshFilters = GetComponentsInChildren<MeshFilter>();

        FindPlayer();
    }

    void Update()
    {
        if (playerTarget == null)
        {
            FindPlayer();
            return;
        }

        if (Stunned) return;

        switch (currentState)
        {
            case State.Idle:
                HandleIdle();
                break;

            case State.Lunging:
                HandleLungeMovement();
                break;

            case State.Cooldown:
                HandleCooldown();
                break;
        }

        AttackPlayer();
    }

    private void HandleIdle()
    {
        HandleFacingPlayer();

        float distance = Vector3.Distance(transform.position, playerTarget.position);
        if (distance <= detectionRadius)
        {
            StartLunge();
        }
    }

    private void StartLunge()
    {
        lungeTargetPos = playerTarget.position;
        lungeTargetPos.y = transform.position.y;
        lungeTargetPos = BlockLunge(lungeTargetPos);

        hasDealtLungeDamage = false;
        currentState = State.Lunging;
    }

    // Enemy lunges to locked player location and transitions to pause state upon arrival
    private void HandleLungeMovement()
    {
        float step = lungeSpeed * SpeedMulti * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, lungeTargetPos, step);

        if (enableAfterimage && Time.time >= nextAfterimageTime)
        {
            SpawnAfterimage();
            nextAfterimageTime = Time.time + afterimageSpawnInterval;
        }

        if (Vector3.Distance(transform.position, lungeTargetPos) <= 0.05f)
        {
            transform.position = lungeTargetPos;
            stateTimer = pauseAfterLunge;
            currentState = State.Cooldown;
        }
    }

    private Vector3 BlockLunge(Vector3 target)
    {
        Vector3 travel = target - transform.position;
        float distance = travel.magnitude;
        if (distance < 0.01f) return target;
        Vector3 dir = travel / distance;

        Vector3 origin = transform.position;
        float radius = 0.4f;
        if (TryGetComponent<Collider>(out var body))
        {
            origin = body.bounds.center;
            radius = Mathf.Min(body.bounds.extents.x, body.bounds.extents.z) * 0.9f;
        }

        RaycastHit[] hits = Physics.SphereCastAll(origin, radius, dir, distance, obstacleMask, QueryTriggerInteraction.Ignore);
        float closest = distance;
        foreach (var hit in hits)
        {
            if (hit.collider.transform.IsChildOf(transform)) continue;     
            if (hit.distance <= 0f) continue;                              
            if (hit.collider.GetComponentInParent<Player>() != null) continue; 
            closest = Mathf.Min(closest, hit.distance);
        }

        return transform.position + dir * Mathf.Max(0f, closest - 0.05f);
    }

    private void HandleCooldown()
    {
        HandleFacingPlayer();

        stateTimer -= Time.deltaTime * SpeedMulti;
        if (stateTimer <= 0f)
        {
            currentState = State.Idle;
        }
    }

    private void HandleFacingPlayer()
    {
        Vector3 lookDir = playerTarget.position - transform.position;
        lookDir.y = 0f;

        if (lookDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }
    }

    private void AttackPlayer()
    {
        if (Time.time < nextAttackTime) return;

        float distanceToPlayer = Vector3.Distance(transform.position, playerTarget.position);
        if (distanceToPlayer <= attackRadius)
        {
            // Prevent hitting multiple times in a single lunge
            if (currentState == State.Lunging && hasDealtLungeDamage) return;

            if (playerTarget.TryGetComponent<PlayerHealth>(out var playerHealth))
            {
                playerHealth.TakeDamage(attackDamage);
            }

            hasDealtLungeDamage = true;
            nextAttackTime = Time.time + (attackCooldown / SpeedMulti);
        }
    }

    private void SpawnAfterimage()
    {
        if (meshFilters == null || meshFilters.Length == 0) return;

        foreach (MeshFilter mf in meshFilters)
        {
            if (mf.sharedMesh == null) continue;

            GameObject ghost = new GameObject("MeleeAfterimage");
            ghost.transform.SetPositionAndRotation(mf.transform.position, mf.transform.rotation);
            ghost.transform.localScale = mf.transform.lossyScale;

            MeshFilter ghostFilter = ghost.AddComponent<MeshFilter>();
            ghostFilter.sharedMesh = mf.sharedMesh;

            MeshRenderer ghostRenderer = ghost.AddComponent<MeshRenderer>();
            Material ghostMat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            ghostMat.color = afterimageColor;
            ghostRenderer.material = ghostMat;

            var entry = (ghost, ghostMat);
            activeAfterimages.Add(entry);

            StartCoroutine(FadeAndDestroyAfterimage(entry));
        }
    }

    private IEnumerator FadeAndDestroyAfterimage((GameObject ghost, Material mat) entry)
    {
        float elapsed = 0f;
        Color startColor = entry.mat.color;

        while (elapsed < afterimageLifetime)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(startColor.a, 0f, elapsed / afterimageLifetime);
            entry.mat.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            yield return null;
        }

        Destroy(entry.mat);
        Destroy(entry.ghost);
    }
    private void OnDestroy()
    {
        foreach (var entry in activeAfterimages)
        {
            if (entry.mat != null) Destroy(entry.mat);
            if (entry.ghost != null) Destroy(entry.ghost);
        }
        activeAfterimages.Clear();
    }

    private void FindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTarget = playerObj.transform;
        }
    }
}
using UnityEngine;
using System.Collections;

public class Animal : MonoBehaviour
{
    public enum State
    {
        Entering,
        Wandering,
        Interested,
        Fleeing,
        Resting,
        Leaving
    }

    public enum Interest
    {
        None,
        Wander,
        Cluster,
        Flee
    }

    [Header("Wander Steering")]
    public float wanderStrength = 1.2f;
    public float wanderSpeed = 0.2f;
    public float wanderRadius = 2f;

    public float planeWidth;
    public float planeHeight;

    [Header("Feedback Particles")]
    public ParticleSystem plusFeedback;
    public ParticleSystem minusFeedback;

    private AnimalType type;
    private State state;

    private float speed;
    private float turnSpeed;

    private Vector3 targetPos;
    private float wanderSeedX;
    private float wanderSeedY;

    private float stateTimer;

    private Vector3 lastStuckCheckPos;
    private float stuckTimer = 0f;
    private float stuckThreshold = 2f;

    private Interest interest = Interest.Wander;

    // Public accessors for external scripts to read animal state
    public bool IsLeaving => state == State.Leaving;
    public bool IsResting => state == State.Resting;
    public bool IsBusyState =>
        state == State.Resting ||
        state == State.Interested ||
        state == State.Fleeing;
    public State CurrenState => state;
    public AnimalType Type => type;
    public Vector3 CurrentTarget => targetPos;
    public float RestTimeRemaining => stateTimer;

    private static int animalCounter = 0;
    private string animalName;

    // Initialise the animal with its type, plane dimensions and a unique name
    public void Initialize(AnimalType type, float width, float height)
    {
        this.type = type;
        this.planeWidth = width;
        this.planeHeight = height;

        animalName = $"{type}_{animalCounter++}";
        gameObject.name = animalName;

        wanderSeedX = Random.Range(0f, 1000f);
        wanderSeedY = Random.Range(0f, 1000f);

        SetupStats();
        EnterPark();
    }

    // Play the positive or negative feedback particle system based on the marker change
    public void ShowFeedback(bool isPositive)
    {
        if (isPositive)
        {
            if (minusFeedback != null)
            {
                minusFeedback.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }

            if (plusFeedback != null)
            {
                plusFeedback.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                plusFeedback.Play();
            }
        }
        else
        {
            if (plusFeedback != null)
            {
                plusFeedback.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
            
            if (minusFeedback != null)
            {
                minusFeedback.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                minusFeedback.Play();
            }
        }
    }

    // Set movement speed and turn speed based on the animal's species
    void SetupStats()
    {
        switch (type)
        {
            case AnimalType.DaubentonsBat:
                speed = 2.5f;
                turnSpeed = 4f;
                break;
            
            case AnimalType.SmallTortoiseshell:
                speed = 1.2f;
                turnSpeed = 6f;
                break;
            
            case AnimalType.HouseSparrow:
            case AnimalType.LongTailedTit:
                speed = 2f;
                turnSpeed = 5f;
                break;
            
            case AnimalType.Hedgehog:
                speed = 0.8f;
                turnSpeed = 2f;
                break;
        }
    }

    void Update()
    {
        stateTimer -= Time.deltaTime;

        // Detect and resolve stuck animals by assigning a new random target
        if (state != State.Resting && state != State.Leaving)
        {
            if (Vector3.Distance(transform.position, lastStuckCheckPos) < 0.05f)
            {
                stuckTimer += Time.deltaTime;

                if (stuckTimer > stuckThreshold)
                {
                    stuckTimer = 0f;
                    lastStuckCheckPos = transform.position;
                    ForceUnstuck();
                }
            }
            else
            {
                stuckTimer = 0f;
                lastStuckCheckPos = transform.position;
            }
        }

        switch (state)
        {
            case State.Wandering:
                Move();
                break;

            case State.Entering:
            case State.Interested:
            case State.Fleeing:
                Move();
                break;
            
            case State.Resting:
                if (stateTimer <= 0f)
                {
                    switch (interest)
                    {
                        case Interest.Cluster:
                            SetState(State.Wandering);
                            break;
                        
                        case Interest.Flee:
                            SetState(State.Fleeing);
                            break;
                        
                        case Interest.Wander:
                        default:
                            SetState(State.Wandering);
                            break;
                    }
                }
                else
                {
                    float t = Time.time * 0.4f;
                    float noise = Mathf.PerlinNoise(wanderSeedX, t);
                    float targetAngle = noise * 360f;
                    Quaternion targetRot = Quaternion.Euler(0, targetAngle, 0);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 0.8f);
                }
                break;
            
            case State.Leaving:
                Move();
                if (IsOutsidePark())
                {
                    Destroy(gameObject);
                }
                break;
        }
    }

    // Transition to a new state and apply state-specific initialisation
    public void SetState(State newState)
    {
        if (state == newState)
        {
            return;
        }

        state = newState;

        switch (state)
        {
            case State.Wandering:
                stateTimer = Random.Range(2f, 5f);
                PickRandomTarget();
                break;
            
            case State.Resting:
                stateTimer = GetRestTime();
                break;
        }
    }

    // Assign a new random walkable target to resolve a stuck animal
    void ForceUnstuck()
    {
        targetPos = GetRandomWalkable();
        SetState(State.Wandering);
    }

    // Set the current interest, which influences behaviour after resting
    public void SetInterest(Interest newInterest)
    {
        interest = newInterest;
    }

    // Begin entering the park by moving toward a random walkable position
    public void EnterPark()
    {
        targetPos = GetRandomWalkable();
        state = State.Entering;
    }

    // Begin leaving the park by moving toward the given exit position
    public void StartLeaving(Vector3 exitPos)
    {
        state = State.Leaving;
        targetPos = exitPos;
    }

    // Set a new movement target if it is valid, otherwise enter resting state
    public void SetTarget(Vector3 pos)
    {
        if (!IsValidTarget(pos))
        {
            if (state != State.Resting)
            {
                SetState(State.Resting);
            }
            
            return;
        }

        if (Vector3.Distance(targetPos, pos) < 0.1f)
        {
            return;
        }
        
        targetPos = pos;
    }

    // Move the animal toward its target using wander steering
    void Move()
    {
        if (state != State.Leaving && state != State.Resting && !IsValidTarget(targetPos))
        {
            SetState(State.Resting);
            return;
        }

        Vector3 dir;

        if (state == State.Leaving)
        {
            // Move directly toward the exit without wander influence
            dir = (targetPos - transform.position).normalized;
        }
        else
        {
            Vector3 toTarget = (targetPos - transform.position).normalized;
            Vector3 wander = GetWanderSteering();
            dir = (toTarget + wander).normalized;
        }

        transform.position += dir * speed * Time.deltaTime;

        if (dir != Vector3.zero)
        {
            Quaternion rot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, Time.deltaTime * turnSpeed);
        }

        if (Vector3.Distance(transform.position, targetPos) < 0.3f)
        {
            OnReachedTarget();
        }
    }

    // Handle arrival at the current target based on the active state
    void OnReachedTarget()
    {
        if (state == State.Entering)
        {
            SetState(State.Wandering);
            return;
        }

        if (state == State.Wandering)
        {
            if (Random.value < 0.15f)
            {
                SetState(State.Resting);
            }
            else
            {
                PickRandomTarget();
            }

            return;
        }

        if (state == State.Interested)
        {
            if (Random.value < 0.5)
            {
                SetState(State.Resting);
            }
            else
            {
                SetState(State.Wandering);
            }
            
            return;
        }

        if (state == State.Resting)
        {
            return;
        }
    }

    // Pick a new random walkable position as the movement target
    void PickRandomTarget()
    {
        targetPos = GetRandomWalkable();
    }

    // Return a random walkable world position from the mask, or stay in place if unavailable
    Vector3 GetRandomWalkable()
    {
        var mask = MaskProjectionLoader.Instance;

        if (mask == null)
        {
            return transform.position;
        }

        Vector3 result = mask.GetRandomWalkable(planeWidth, planeHeight);

        if (result == Vector3.zero)
        {
            return transform.position;
        }

        return result;
    }

    // Generate a Perlin noise-based wander offset to add organic movement variation
    Vector3 GetWanderSteering()
    {
        float t = Time.time * wanderSpeed;

        float noiseX = (Mathf.PerlinNoise(wanderSeedX, t) - 0.5f) * 2f;
        float noiseZ = (Mathf.PerlinNoise(wanderSeedY, t) - 0.5f) * 2f;

        Vector3 wander = new Vector3(noiseX, 0, noiseZ);

        return wander * wanderStrength;
    }

    // Return true if the animal has moved outside the park boundary
    bool IsOutsidePark()
    {
        float margin = 1f;

        return transform.position.x < -planeWidth / 2f - margin ||
            transform.position.x > planeWidth / 2f + margin ||
            transform.position.z < -planeHeight / 2f - margin ||
            transform.position.z > planeHeight / 2f + margin;
    }

    // Return true if the given position lies within the walkable play area
    bool IsValidTarget(Vector3 pos)
    {
        var mask = MaskProjectionLoader.Instance;

        if (mask == null)
        {
            return true;
        }

        return mask.IsWalkable(pos);
    }

    // Return true if the animal is within the given distance of its target
    public bool HasReachedTarget(float threshold = 0.5f)
    {
        return Vector3.Distance(transform.position, targetPos) < threshold;
    }

    // Return the resting duration based on the current interest
    float GetRestTime()
    {
        switch (interest)
        {
            case Interest.Cluster:
                return Random.Range(5f, 12f);
            
            case Interest.Flee:
                return Random.Range(1.5f, 3f);

            case Interest.Wander:
            default:
                return Random.Range(3f, 8f);
        }
    }
}

using System;
using NN;
using UnityEngine;
using UnityEngine.Serialization;

public abstract class Player : MonoBehaviour
{

    public delegate void DeletePlayerHandler(GameObject player, DeathCause cause);
    public delegate void AddPlayerHandler(GameObject player);
    
    public event DeletePlayerHandler DeletePlayer;
    public event AddPlayerHandler AddPlayer;
    
    
    [Header("Controls (not Interactable)")]
    [Range(-3, 3)]
    public float rotationSpeed;
    
    [Range(0, 10)]
    public float movementSpeed;

    [Header("Stats")] 
    public float health = 100f;
    public float hunger = 50f;
    public float timeToLive = 100f;
    
    [Header("Properties")]
    public float rayLength = 10f;
    public float[] rayDirections;
    private float attackDamage = 10f;
    private float foodHungerRestore = 20f;
    private float foodHungerDecreasePerTime = 0.01f;
    private float foodHungerDecreasePerAction = 1f;
    
    private float foodRegenerationThreshold = 90f;
    private float foodRegenerationPerTime = 0.05f;
    private float maxHealth = 100f;
    private float maxHunger = 100f;

    private float foodReproductionThreshold = 55f;
    private float foodReproductionDecrease = 10f;
    
    private float ageSpeed = 0.005f;
    
    public int team;
    
    [Header("Other")]
    public ActionTrigger actionTrigger;
    public ActionTrigger reproducticonTrigger;
    
    
    protected Rigidbody2D rigidbody2D;
    private PlayerControllerNeuralNetwork _playerController = new();
    
    public INeuralNetwork neuralNetwork
    {
        get => _playerController.neuralNetwork;
        set => _playerController.neuralNetwork = value;
    }

    public INeuralNetwork InitNeuralNetwork()
    {
        _playerController.InitNetwork();
        return _playerController.neuralNetwork;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }

    
    protected virtual void FixedUpdate()
    {
        var hits = ShootRays(rayDirections);
        var move =  _playerController.CalculateNextMove(health, hunger, hits);
        movementSpeed = move.MovementSpeed;
        rotationSpeed = move.RotationSpeed;
        
        Move(move.MovementSpeed, move.RotationSpeed);

        if (move.Action) Action();

        
        CheckReproduction();
        UpdateLifeStats();
    }

    protected void UpdateLifeStats()
    {
        if (hunger >= foodRegenerationThreshold)
        {
            health = Math.Min(maxHealth, health + foodRegenerationPerTime);
        }
        
        hunger -= foodHungerDecreasePerTime;
        if (hunger <= 0)
        {
            Die(DeathCause.Starved);
        }

        timeToLive -= ageSpeed;
        if (timeToLive <= 0)
        {
            Die(DeathCause.TimeToLiveExpired);
        }
    }

    protected void CheckReproduction()
    {
        if(hunger <  foodReproductionThreshold) return;
        foreach (var go in reproducticonTrigger.objectsInTrigger)
        {
            if (go.CompareTag("Player"))
            {

                Player player = EvolutionController.Instance.GetPlayerFromGameObject(go);
                if (player.team == team && player.hunger >= foodReproductionThreshold)
                {
                    //Debug.Log("Reproduce");
                   var newPlayer =  Reproduce(player);
                   //AddPlayer?.Invoke(newPlayer);
                   hunger -= foodReproductionDecrease;
                   player.hunger -= foodReproductionDecrease;
                   break;
                }
            }
        }
    }

    protected void Move(float movementSpeed, float rotationSpeed)
    {
        Vector2 dir = new Vector2(Mathf.Cos((rigidbody2D.rotation) * Mathf.Deg2Rad), Mathf.Sin((rigidbody2D.rotation) * Mathf.Deg2Rad));


        rigidbody2D.MoveRotation(rigidbody2D.rotation + rotationSpeed);
        rigidbody2D.MovePosition(rigidbody2D.position + dir * (movementSpeed*0.02f));
    }

    protected RayHit[] ShootRays(float[] rayDirections)
    {
        RayHit[] rayHits = new RayHit[rayDirections.Length];
        for(int i = 0; i < rayDirections.Length; i++)
        {
            rayHits[i] = ShootRay(rayDirections[i]);
        }
        return rayHits;
    }
    
    protected virtual RayHit ShootRay(float angle)
    {
        float rayOffset = transform.localScale.x/2f + 0.02f;

        Vector2 rayDirection = new Vector2(Mathf.Cos((angle+rigidbody2D.rotation) * Mathf.Deg2Rad), Mathf.Sin((angle+rigidbody2D.rotation) * Mathf.Deg2Rad));
        Vector2 rayStart = (Vector2)transform.position + rayDirection * rayOffset;
        
        
        RaycastHit2D rayHit = Physics2D.Raycast(rayStart, rayDirection, rayLength);
        
        if (rayHit)
        {
            HitType hitType;
            if (rayHit.transform.CompareTag("Player"))
            {
                if (EvolutionController.Instance.GetPlayerFromGameObject(rayHit.transform.gameObject).team != team)
                {
                    hitType = HitType.Enemy;
                }
                else
                {
                    hitType = HitType.Mate;
                }
            }
            else if (rayHit.transform.CompareTag("Food"))
            {
                hitType = HitType.Food;
            }
            else
            {
                hitType = HitType.Wall;
            }
            
            
            return new RayHit(hitType, rayHit.distance);
        }
        else
        {
            return new RayHit(HitType.None, rayLength);
        }
        
        
        
    }


    protected void Action()
    {
        Debug.Log("Action");
        hunger -= foodHungerDecreasePerAction;
        int i = 0;
        int count = actionTrigger.objectsInTrigger.Count;
        while (i < actionTrigger.objectsInTrigger.Count)
        {
            if(actionTrigger.objectsInTrigger[i].CompareTag("Food"))
            {
                Destroy(actionTrigger.objectsInTrigger[i]);
                hunger = Math.Min(hunger + foodHungerRestore, maxHunger);
                //Debug.Log("Essen gegessen");
            }
            else if(actionTrigger.objectsInTrigger[i].CompareTag("Player"))
            {

                Player player = EvolutionController.Instance.GetPlayerFromGameObject(actionTrigger.objectsInTrigger[i]);
                if (player.team != team)
                {
                    //Debug.Log("Attacked");
                    Attack(player);
                }
            }
            
            if (actionTrigger.objectsInTrigger.Count == count - 1)
            {
                count = actionTrigger.objectsInTrigger.Count;
            }
            else
            {
                i++;
            }
            
        }
        
    }



    private void Attack(Player player)
    {
        player.TakeDamage(attackDamage);
    }
    
    
    public void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0) Die(DeathCause.Killed);
    }
    
    private void Die(DeathCause cause)
    {
        DeletePlayer?.Invoke(gameObject,cause);
    }

    protected abstract GameObject Reproduce(Player otherPlayer);

}

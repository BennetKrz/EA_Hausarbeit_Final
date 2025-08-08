using UnityEngine;

public class PlayerControllable : Player
{
    private bool _attack = false;
    protected override void FixedUpdate()
    {
        Move(movementSpeed,rotationSpeed );
        ShootRays(rayDirections);
        if (_attack)
        {
            Action();
            _attack =  false;
        }
        
        CheckReproduction();
        UpdateLifeStats();
    }

    private void Update()
    {
        movementSpeed = Mathf.Max(Input.GetAxis("Vertical"), 0) * 10;
        rotationSpeed = -Input.GetAxis("Horizontal")*3;
        if (Input.GetKeyDown(KeyCode.Space)) _attack = true;
    }
    
    
    
    protected override RayHit ShootRay(float angle)
    {
        float rayOffset = transform.localScale.x/2f + 0.02f;

        Vector2 rayDirection = new Vector2(Mathf.Cos((angle+rigidbody2D.rotation) * Mathf.Deg2Rad), Mathf.Sin((angle+rigidbody2D.rotation) * Mathf.Deg2Rad));
        Vector2 rayStart = (Vector2)transform.position + rayDirection * rayOffset;
        float realRayLength = rayLength-rayOffset;
        
        
        RaycastHit2D rayHit = Physics2D.Raycast(rayStart, rayDirection, realRayLength);

        
        
        if (rayHit)
        {
            Debug.DrawRay(rayStart, rayDirection * rayHit.distance, Color.red);
        }
        else
        {
            Debug.DrawRay(rayStart, rayDirection  * realRayLength, Color.blue);

        }

        return new RayHit(HitType.Wall, rayHit.distance);
    }

    protected override GameObject Reproduce(Player otherPlayer)
    {
        var go = Instantiate(gameObject, transform.position, Quaternion.identity,transform.parent);
        go.GetComponent<Player>().hunger = 50;
        return go;
    }
}

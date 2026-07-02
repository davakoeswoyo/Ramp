using System;
using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float baseSpeed = 5f, boostAmount = 8f, turnSpeed = 3.5f, maxSpeed = 30f, airDrag = 0.996f;
    public LayerMask groundLayer;

    public static event Action OnBoostApplied;
    
    private Rigidbody _rigidbody;
    private readonly float _groundCheckRadius = 1f;
    private bool _isGrounded;

    private Coroutine _delayedboostCoroutine;

    void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.detectCollisions = true;
    }
    
    void FixedUpdate()
    { 
        CheckGroundStatus();
        MovePlayer();
        TurnPlayer();
        ApplyAirDrag();
    }

    void OnEnable()
    {
        RespawnManager.OnPlayerRespawn += ApplyDelayedBoost;
    }

    void OnDisable()
    {
        RespawnManager.OnPlayerRespawn -= ApplyDelayedBoost;
    }

    private void CheckGroundStatus()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, _groundCheckRadius, groundLayer);
        _isGrounded = colliders.Length > 0;
    }
    
    private void MovePlayer()
    {
        Vector3 forwardForce = new Vector3(0, 0, transform.forward.normalized.z) * baseSpeed;
        _rigidbody.AddForce(forwardForce);
    }

    private void TurnPlayer()
    {
        if (Input.touchCount <= 0) 
            return;
        
        Touch touch = Input.GetTouch(0);
            
        float moveDirection = (touch.position.x < Screen.width / 2) ? -1f : 1f;
        _rigidbody.AddForce(new Vector3(moveDirection * turnSpeed, 0f, 0f));
    }

    private void ApplyAirDrag()
    {
        if (_isGrounded) 
            return;
        
        Vector3 velocity = _rigidbody.linearVelocity;
        velocity.z *= airDrag;
        _rigidbody.linearVelocity = velocity;
    }
    
    public void ApplyBoost()
    {
        _rigidbody.AddForce(_rigidbody.linearVelocity * boostAmount, ForceMode.Impulse);
        OnBoostApplied?.Invoke();
    }

    private void ApplyDelayedBoost()
    {
        _delayedboostCoroutine ??= StartCoroutine(ApplyDelayedBoostCoroutine());
    }

    private IEnumerator ApplyDelayedBoostCoroutine()
    {
        yield return new WaitForSeconds(1f);
        
        ApplyBoost();
    }
}

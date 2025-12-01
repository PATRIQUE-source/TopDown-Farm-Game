using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Character : MonoBehaviour
{
    [SerializeField] private float _speed;
    public float speed
    {
        get { return _speed; }
        set { _speed = value; }
    }
    [SerializeField] private float runSpeed;

    private float _initialSpeed;
    public float initialSpeed
    {
        get { return _initialSpeed; }
        set { _initialSpeed = value; }
    }

    private Rigidbody2D rig;
    private PlayerInventory playerInventory;
    private HUDController hudController;

    private int _handlingObject;
    public int handlingObject
    {
        get { return _handlingObject; }
        set { _handlingObject = value; }
    }

    private bool _isRunning;
    public bool isRunning
    {
        get { return _isRunning; }
        set { _isRunning = value; }
    }

    private bool _isRolling;
    public bool isRolling
    {
        get { return _isRolling; }
        set { _isRolling = value; }
    }

    private bool _isCutting;
    public bool isCutting
    {
        get { return _isCutting; }
        set { _isCutting = value; }
    }

    private bool _isDigging;
    public bool isDigging
    {
        get { return _isDigging; }
        set { _isDigging = value; }
    }

    private bool _isWatering;
    public bool isWatering
    {
        get { return _isWatering; }
        set { _isWatering = value; }
    }
    
    private bool _isAttacking;
    public bool isAttacking
    {
        get { return _isAttacking; }
        set { _isAttacking = value; }
    }

    private bool _cantMove;
    public bool cantMove
    {
        get { return _cantMove; }
        set { _cantMove = value; }
    }

    private Vector2 _direction;
    public Vector2 direction
    {
        get { return _direction; }
        set { _direction = value; }
    }

    private void Start()
    {
        rig = GetComponent<Rigidbody2D>();
        playerInventory = GetComponent<PlayerInventory>();
        hudController = FindAnyObjectByType<HUDController>();
        initialSpeed = speed;
    }

    private void Update()
    {
        if (!cantMove)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                handlingObject = 1;
                hudController.IconAlpha(handlingObject);
            }
            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                handlingObject = 2;
                hudController.IconAlpha(handlingObject);
            }
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                handlingObject = 3;
                hudController.IconAlpha(handlingObject);
            }
            if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                handlingObject = 4;
                hudController.IconAlpha(handlingObject);
            }

            OnInput();

            OnRun();

            OnRolling();

            OnCutting();

            OnDigging();

            OnWatering();
        }
    }

    private void FixedUpdate()
    {
        if (!cantMove)
        {
            OnMove();
        }
    }

    #region Movement

    void OnInput()
    {
        _direction = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    }

    void OnMove()
    {
        rig.MovePosition(rig.position + _direction * speed * Time.fixedDeltaTime);
    }

    void OnRun()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            speed = runSpeed;
            isRunning = true;
        }

        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            speed = initialSpeed;
            isRunning = false;
        }
    }

    void OnRolling()
    {
        if (Input.GetMouseButtonDown(1))
        {
            isRolling = true;
        }

        if (Input.GetMouseButtonUp(1))
        {
            isRolling = false;
        }
    }

    void OnCutting()
    {
        if (handlingObject == 1)
        {
            if (Input.GetMouseButtonDown(0))
            {
                isCutting = true;
                speed = 0f;
            }
            if (Input.GetMouseButtonUp(0))
            {
                isCutting = false;
                speed = initialSpeed;
            }
        }
        else
        {
            isCutting = false;
        }
    }

    void OnDigging()
    {
        if (handlingObject == 2)
        {
            if (Input.GetMouseButtonDown(0))
            {
                isDigging = true;
                speed = 0f;
            }
            if (Input.GetMouseButtonUp(0))
            {
                isDigging = false;
                speed = initialSpeed;
            }
        }
        else
        {
            isDigging = false;
        }
    }

    void OnWatering()
    {
        if (handlingObject == 3)
        {
            if (Input.GetMouseButtonDown(0) && playerInventory.currentWater > 0)
            {
                isWatering = true;
                speed = 0f;
            }
            if (Input.GetMouseButtonUp(0) || playerInventory.currentWater <= 0)
            {
                isWatering = false;

                speed = initialSpeed;
                
                if (Input.GetKeyDown(KeyCode.LeftShift))
                {
                    speed = runSpeed;
                }
            }

            if (isWatering)
            {
                playerInventory.currentWater -= 0.05f;
            }
        }
        else
        {
            isWatering = false;
        }
    }

    #endregion Movement
}

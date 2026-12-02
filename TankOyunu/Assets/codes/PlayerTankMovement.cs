using UnityEngine;

public class PlayerTankMovement : MonoBehaviour
{
  [SerializeField] private float moveSpeed = 5f;
  [SerializeField] private float boostSpeed = 8f;
  [SerializeField] private float turnSpeed = 2.4f;
  private Rigidbody tankRigidbody;
  private float moveInput;
  private float turnInput;
  private float currentInput;
  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

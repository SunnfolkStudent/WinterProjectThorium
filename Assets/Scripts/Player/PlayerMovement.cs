using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    #region Variables
    
    [SerializeField] private float moveSpeed; 
    
    private Transform _transform; 
    private Rigidbody2D _rigidbody2D;
    public Transform playerAim;
    
    #endregion
    
    private void Start()
    {
        _transform = GetComponent<Transform>();
        _rigidbody2D = GetComponent<Rigidbody2D>();
        
        
    }

    public void UpdateMovement(Vector2 moveDirection)
    {
        _rigidbody2D.linearVelocity = moveDirection * moveSpeed;
        
        if (moveDirection.x != 0)
        {
            _transform.localScale = new Vector2(Mathf.Sign(moveDirection.x), 
                    _transform.localScale.y);
        }
    }
    
}

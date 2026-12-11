using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    #region Variables
    
    [SerializeField] private float moveSpeed; 
    
    private Transform _transform; 
    private Rigidbody2D _rigidbody2D;
    public Transform playerAim;
    public FMODUnity.EventReference f_walk;
    
    #endregion
    
    private void Start()
    {
        _transform = GetComponent<Transform>();
        _rigidbody2D = GetComponent<Rigidbody2D>();
        
        
    }

    public void UpdateMovement(Vector2 moveDirection)
    {
        _rigidbody2D.linearVelocity = moveDirection * moveSpeed;
        
        Vector3 vector3 = (Vector3.left * moveDirection.normalized.x +  Vector3.down * moveDirection.normalized.y) ;
        playerAim.rotation = Quaternion.LookRotation(Vector3.forward, vector3);
      
        
        if (moveDirection.x != 0)
        {
            _transform.localScale = new Vector2(Mathf.Sign(moveDirection.x), 
                    _transform.localScale.y);
            playerAim.localScale = new Vector2(Mathf.Sign(moveDirection.x), 
                playerAim.localScale.y);
            FMODUnity.RuntimeManager.PlayOneShotAttached(f_walk, gameObject);
        }
    }

    private void LateUpdate()
    {
        
    }


}

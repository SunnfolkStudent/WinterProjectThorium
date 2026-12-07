using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputManager : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform[] spawnPoints;
    
    private HashSet<Gamepad> joinedGamepads = new HashSet<Gamepad>();
    public bool arrowsJoined = false;
    public bool wasdJoined = false;

    private PlayerInputManager _input;
    public List<GameObject> players;
    
}

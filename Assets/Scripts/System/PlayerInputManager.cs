using System;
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

    private void Update()
    {
        if (Keyboard.current == null) return;
        
        if (!wasdJoined && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            var player = PlayerInput.Instantiate(playerPrefab,
                controlScheme: "Keyboard&Mouse",
                pairWithDevice: Keyboard.current);
            players.Add(player.gameObject);
            
           // print("asdasd");
            
            if (spawnPoints.Length > 0)
            {
                player.transform.position = spawnPoints[0].position;
            }
            wasdJoined = true;
        }
        
        if (!arrowsJoined && Keyboard.current.rightShiftKey.wasPressedThisFrame)
        {
            var player = PlayerInput.Instantiate(playerPrefab,
                controlScheme: "ArrowKeys",
                pairWithDevice: Keyboard.current);
            players.Add(player.gameObject);
            if (spawnPoints.Length > 1)
            {
                player.transform.position = spawnPoints[1].position;
            }
            arrowsJoined = true;
        }

        foreach (var gamepad in Gamepad.all)
        {
            if (gamepad.buttonSouth.wasPressedThisFrame && !joinedGamepads.Contains(gamepad))
            {
                var player = PlayerInput.Instantiate(playerPrefab, controlScheme: "Gamepad", pairWithDevice: gamepad);
                joinedGamepads.Add(gamepad);
                players.Add(player.gameObject);
            }
        }

        
    }
}

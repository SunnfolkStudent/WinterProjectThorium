using System;
using System.Collections;
using UnityEngine;

public class Player1Attack : MonoBehaviour
{

    public GameObject player1HeavyAttack;
    public GameObject player1LightAttack;
    
    private bool isAttacking = false;
    public float atkTimer;
    public float heavyAttackTimer;
    public float lightAttackTimer;


    private void Update()
    {
        CheckMeleeTimer();
        
    }


    public void UpdateAttack(bool attackPressed)
    {
        if (attackPressed)
        {
            if (!isAttacking)
            {
                print("HELLP?");
                player1HeavyAttack.SetActive(true);
                isAttacking = true;
                //Animation
                //Sound effect
            }

        }

    }

    private void CheckMeleeTimer()
    {
        if (isAttacking)
        {
            atkTimer += Time.deltaTime;
            if (atkTimer >= heavyAttackTimer)
            {
                isAttacking = false;
                atkTimer = 0;
                player1HeavyAttack.SetActive(false);
                
            }
        }

    }
}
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


    public void UpdateAttack(bool attackPressed, bool attackPressed2)
    {
        if (attackPressed2)
        {
            print("Heavy1");
            if (!isAttacking)
            {
                player1HeavyAttack.SetActive(true);
                isAttacking = true;
                //Animation
                //Sound effect
                
                
            }

        }
        else if (attackPressed)
        {
            print("Light1");
            if (!isAttacking)
            {
                player1LightAttack.SetActive(true);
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
                player1LightAttack.SetActive(false);
                
            }
        }

    }
}
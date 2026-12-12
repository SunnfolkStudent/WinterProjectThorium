using UnityEngine;

public class Player1Attack : MonoBehaviour
{

    public GameObject player1HeavyAttack;
    public GameObject player1LightAttack;
    
    private bool isAttackingLight = false;
    private bool isAttackingHeavy = false;
    public float atkTimer;
    public float heavyAttackTimer;
    public float lightAttackTimer;

    public FMODUnity.EventReference f_heavyAttack;
    public FMODUnity.EventReference f_ligthAttack;

    private void Update()
    {
        CheckMeleeTimer();
    }

    public void UpdateAttack2(bool attackPressed2)
    {
        if (!attackPressed2) return;
            print("Heavy1");
            player1HeavyAttack.SetActive(true);
            isAttackingHeavy = true;
            //Animation
            FMODUnity.RuntimeManager.PlayOneShotAttached(f_heavyAttack, gameObject);
            
        
    }
    public void UpdateAttack(bool attackPressed)
    {

        if (!attackPressed) return;
            print("Light1");
            player1LightAttack.SetActive(true);
            isAttackingLight = true;
            //Animation
            FMODUnity.RuntimeManager.PlayOneShotAttached(f_ligthAttack, gameObject);
        

    }

    private void CheckMeleeTimer()
    {
        if (isAttackingHeavy)
        {
            atkTimer += Time.deltaTime;
            if (atkTimer >= heavyAttackTimer)
            {
                isAttackingHeavy = false;
                atkTimer = 0;
                player1HeavyAttack.SetActive(false);
                player1LightAttack.SetActive(false);
                
            }
        }
        else if (isAttackingLight)
        {
            atkTimer += Time.deltaTime;
            if (atkTimer >= lightAttackTimer)
            {
                isAttackingLight = false;
                atkTimer = 0;
                player1HeavyAttack.SetActive(false);
                player1LightAttack.SetActive(false);
            }
        }

    }
}
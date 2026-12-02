using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public class EnemyUnit : Unit
{
    Dictionary<int, AnimationClip[]> attackTypes = new Dictionary<int, AnimationClip[]>();
    public AnimationClip[] meleeList;
    public AnimationClip[] rangedList;
    public string[] attackList;
    public float percentage;
    private bool attackingCoroutineRunning;
    private float speed = 10.0f;
    private Vector2 startingPos;
    private int selectedAttack;
    [SerializeField] private AudioClip clawSound;
    public bool isDmgReduced;
    public int lessenedValue;
    public override void Start()
    {
        base.Start();
        percentage = health.getCurrentHealth() / health.getMaxHealth();
        healthbar_img.fillAmount = percentage;
        startingPos = transform.position;
        attackTypes.Add(0, meleeList);
        attackTypes.Add(1, rangedList);
        lessenedValue = damageAmount;
        WeaknessPotion.onDebuff += WeaknessPotion_onDebuff;
        Health.onDie += enemyDeath;
    }

    private void WeaknessPotion_onDebuff(int weaknessAmt)
    {
        lessenedValue = lessenedValue - weaknessAmt;
        isDmgReduced = true;
    }

    public void clawAttackSound()
    {
        attackSource.PlayOneShot(clawSound);
    }

    void Update()
    {
        percentage = health.getCurrentHealth() / health.getMaxHealth();
        healthbar_img.fillAmount = percentage;
        if (isAttacking == true)
        {
            startAttack();
        }
    }

    public Health getHealthValue()
    {
        return health;
    }

    IEnumerator Hurt()
    {
        unitAnimator.SetTrigger("hit");
        yield return new WaitForSeconds(1f);
        unitAnimator.SetTrigger("idle");
    }
    private void OnEnable()
    {
        Health.onTakeDamage += Health_onTakeDamage;
    }

    
    private void Health_onTakeDamage()
    {
        StartCoroutine(Hurt());
    }

    public void startAttack()
    {
        if (GameState.Instance.PlayerPrefab != null && !attackingCoroutineRunning && health.getCurrentHealth() > 0)
        {
            attackingCoroutineRunning = true;
            selectedAttack = Random.Range(0, 2);
            StartCoroutine(attackEnemy(attackList[selectedAttack]));
        }
    }

    IEnumerator attackEnemy(string attackName)
    {
        GameObject playerRef = GameState.Instance.PlayerPrefab;
        if (selectedAttack == 0 || selectedAttack == 2)
        {
            float distance = Vector2.Distance(transform.position, playerRef.transform.position);
            while (distance > 1.5f)
            {
                float walk = speed * Time.deltaTime;
                transform.position = Vector2.MoveTowards(transform.position, playerRef.transform.position, walk);
                distance = Vector2.Distance(transform.position, playerRef.transform.position);
                yield return null; //had to look this up bc it was frozen without it
            }
        }
        unitAnimator.Play(attackName);
        yield return new WaitForSeconds(1f);
        unitAnimator.SetTrigger("idle");
        if (selectedAttack == 0 || selectedAttack == 2)
        {
            while (Vector2.Distance(transform.position, startingPos) > 0.05f && isAttacking == true)
            {
                float walk = speed * Time.deltaTime;
                transform.position = Vector2.MoveTowards(transform.position, startingPos, walk);
            }
            yield return null;
            transform.position = startingPos;
        }
        unitAnimator.SetTrigger("idle");
        attackingCoroutineRunning = false;
        isAttacking = false;
        GameState.Instance.endEnemyState();
    }

    public void dealDamage()
    {
        if (GameState.Instance.EnemyPrefab != null)
        {
            GameObject playerRef = GameState.Instance.PlayerPrefab;
            if (isDmgReduced == true)
            {
                playerRef.GetComponent<PlayerUnit>().getHealthValue().dealDmg(lessenedValue);
                isDmgReduced = false;
            }
            else
            {
                playerRef.GetComponent<PlayerUnit>().getHealthValue().dealDmg(damageAmount);
            }
            
        }

    }

    private void OnDisable()
    {
        Health.onTakeDamage -= Health_onTakeDamage;
        Health.onDie -= enemyDeath;
        WeaknessPotion.onDebuff -= WeaknessPotion_onDebuff;
    }
    private void enemyDeath(GameObject unitHp)
    {
        if (this.gameObject != unitHp)
        {
            return;
        }
        Debug.Log("Unit name is " + unitHp.name);
        unitAnimator.SetTrigger("death");
        GameState.Instance.playerWon();
    }
}
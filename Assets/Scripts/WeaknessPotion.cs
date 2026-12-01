using UnityEngine;

public class WeaknessPotion : InventorySlotItem
{
    public int weaknessAmt;
    public GameObject enemyU;
    public int dmgAmt
    {
        get { return enemyU.GetComponent<EnemyUnit>().damageAmount; }
        set { enemyU.GetComponent<EnemyUnit>().damageAmount = value; }
    }
    void Start()
    {
        displayText.text = "Weakness Potion - " + amount.ToString();
        srcImg.sprite = itemImage;
        enemyU = GameObject.FindWithTag("Enemy");
    }

    public void CalculatePercent(int dmg)
    {

    }
    public override void use()
    {
        
    }
}

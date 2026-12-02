using System;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class WeaknessPotion : InventorySlotItem
{
    public static event Action<int> onDebuff;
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

    public int CalculatePercent(int dmg)
    {
        int percent = (int)System.MathF.Ceiling(dmg * 0.35F);
        return percent;
    }
    public override void use()
    {
        if (checkEnough() == true)
        {
            int weaknessAmt = CalculatePercent(dmgAmt);
            onDebuff?.Invoke(weaknessAmt);
            useUp();
        }
        else
        {
            return;
        }
    }
}

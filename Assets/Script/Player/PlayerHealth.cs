using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth;
    [SerializeField] private float hp;
    
    [SerializeField] private Image healthBar;
    
    [SerializeField] private Animator animator;
    private float defense = 0;
    public void ChangeHP(float change)
    {
        if (change < 0)
        {
            change -= defense;
            if(change > 0) return;
        }
        hp -= change;
        if (hp >= maxHealth)
        {
            hp = maxHealth;
        }
        healthBar.fillAmount = (hp / maxHealth) / 100;
        animator.SetTrigger("Damage");
        if (hp <= 0)
        {
            SceneManager.LoadScene(0);
        }
    }

    public void SetDefense(float defense)
    {
        this.defense += defense;
    }
}

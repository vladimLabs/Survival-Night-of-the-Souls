using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerExpController : MonoBehaviour
{
    [SerializeField] private GameObject[] perksPanel;
    [SerializeField] private GameObject panel;
    [SerializeField] private Image xpImage;

    private float xp;

    public void AddXP(float xpToAdd)
    {
        xp += xpToAdd;
        xpImage.fillAmount = xp / 100;

        if (xp >= 100)
        {
            ChooseProgression();
        }
    }

    public void ChooseProgression()
    {
        foreach (GameObject perkPanel in perksPanel)
        {
            perkPanel.SetActive(false);
        }
        
        List<int> selectedIndices = new List<int>();
        while (selectedIndices.Count < 3 && selectedIndices.Count < perksPanel.Length)
        {
            int randomIndex = Random.Range(0, perksPanel.Length);
            if (!selectedIndices.Contains(randomIndex))
            {
                selectedIndices.Add(randomIndex);
                perksPanel[randomIndex].SetActive(true);
            }
        }
    
        panel.SetActive(true);
        xp = 0;
        Time.timeScale = 0;
        xpImage.fillAmount = xp / 100;
    }

    public void Picked()
    {
        Time.timeScale = 1;
        panel.SetActive(false);
    }
}

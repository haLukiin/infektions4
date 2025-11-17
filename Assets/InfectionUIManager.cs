using UnityEngine;
using TMPro;
using JetBrains.Annotations;
using Unity.VisualScripting;
using System.IO;
using UnityEngine.UI;

public class InfectionUIManager : MonoBehaviour
{


    public TextMeshProUGUI healthyText;
    public TextMeshProUGUI sickText;
    public TextMeshProUGUI immuneText;
    public TextMeshProUGUI deadText;

    private int totalAgents = 0;
    

    void Start()
    {

        humanSpawner spawner = FindAnyObjectByType<humanSpawner>();
        if (spawner != null)
        {
            totalAgents = spawner.numberOfSprites;
        }
       



    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            UpdateUI();
        }
    }

    void UpdateUI()
    {
        humanScript[] humans = FindObjectsOfType<humanScript>();

        int healthy = 0;
        int immune = 0;
        int dead = 0;   
        int sick = 0;   

        foreach (humanScript h in humans )
        {
            Debug.Log("Vi testar CurrentState: " + h.currentState);
            if (h.currentState == humanScript.State.Healthy)
            {
                healthy++;
            }

            else if (h.currentState != humanScript.State.Dead)
            {
                dead++;
            }
            else if (h.currentState != humanScript.State.Immune)
            {
                immune++;
            }
            else if (h.currentState != humanScript.State.Sick)
            {
                sick++;
            }
        }

        healthyText.text = "Healthy: " + healthy;
        sickText.text = "Sick: " + sick;
        immuneText.text = "Immune: " + immune;
        deadText.text = "Dead: " + dead;    

        

    }

}

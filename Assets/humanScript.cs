using JetBrains.Annotations;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.VFX;

public class humanScript : MonoBehaviour
{
    public float speed = 5.0f;
    public GameObject spritePrefab;

    public Vector2 areaMin = new Vector2(-8f, -5f);
    public Vector2 areaMax = new Vector2(8f, 5);
    private Vector2 target;
    SpriteRenderer sr;
    public enum State { Healthy, Sick, Immune, Dead }
    public State currentState;

   
    public int infectionChance = 20;
    public int roll;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
      

        RollStartingState();
        UpdateColor();




        PickNewTarget();
        

    }

    // Update is called once per frame
    void Update()
    {
        
        transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);
        if (Vector2.Distance(transform.position, target) < 0.1f)
        {
            PickNewTarget();
        }
       
      

    }
    void PickNewTarget()
    {
        float targetX = Random.Range(areaMin.x, areaMax.x);
        float targetY = Random.Range(areaMin.y, areaMax.y);
        target = new Vector2(targetX, targetY);

      

      
        

    }



    private void OnCollisionEnter2D(Collision2D collision)
    {
     
        Debug.Log("Collision Detected with " + collision.gameObject.name);
        TryBecomeSick(collision.gameObject);
       

        
    }   
    void RollStartingState()
    {
        roll = Random.Range(1, 101);
        if (roll <= 50)
        {
            currentState = State.Sick;
            UpdateColor();
        }
        else if (roll <= 80)    
        {
            currentState = State.Healthy;
            UpdateColor();
        }

        else if (roll <=99)
        {
            currentState = State.Immune;
            UpdateColor();
        }
        else
        {
            currentState = State.Dead;
            UpdateColor();
            
        }   

    }
    void UpdateColor()
    {
        sr = GetComponent<SpriteRenderer>();
        if (roll <= 30)
        {
            sr.color = Color.red;
            currentState = State.Sick;
           
        }
        else if (roll <= 95)
        {
            sr.color = Color.green;
            currentState = State.Healthy;
            
        }
        else if (roll <= 99)
        {
            sr.color = Color.blue;
            currentState = State.Immune;
            
        }
        else
        {
            sr.color = Color.black;
            currentState = State.Dead;
            speed = 0;
            
           
        }   




    }
   
    public void TryBecomeSick(GameObject spritePrefab)
    {
        roll = Random.Range(1, 101);
        
        
        if (currentState == State.Healthy)
        {

           UpdateColor();
        }
        else if (currentState == State.Sick)
        {

           UpdateColor();
        }
        


        

    }  
    



}

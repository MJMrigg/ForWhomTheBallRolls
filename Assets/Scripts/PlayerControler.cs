using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System;
public class PlayerControler : MonoBehaviour
{
    private Rigidbody rb; //Rigid body of the player
    private float movementX; //Movement along the x axis
    private float movementY; //Movement along the y axis
    public float speed = 0; //Movement speed
    private int score = 0; //Player's score
    public TextMeshProUGUI scoreText; //Text on the screen that says the score
    public TextMeshProUGUI endText; //Text that appears when the game ends

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Get rigid body of the player
        rb = GetComponent<Rigidbody>();
        //Set the score
        SetScoreText();
        endText.text = ""; //Hide the end text
    }

    //When player input is detected, move
    void OnMove(InputValue MovementValue)
    {
        //Convert input into vector 2 for movement and get x and y components
        Vector2 movementVector = MovementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    //Set the scoreText to the score
    void SetScoreText()
    {
        scoreText.text = $"Score: {score}";
        if(score >= 12) //If the player has collected all the pickups, display the end text
        {
            endText.text = $"You won! Final Score: {score}";
            Destroy(GameObject.FindGameObjectWithTag("Enemy")); //Destroy the enemy
        }
    }

    //Called every fix frame rat
    void FixedUpdate()
    {
        //Create a Vector3D using the input x and y and move along that vector
        Vector3 movement = new Vector3(movementX, 0.0f, movementY); //Unity automatically handles the reversed z axis
        rb.AddForce(movement*speed);
    }

    //When something collides with the player of the player collides with something that is a phyiscal object
    private void OnCollisionEnter(Collision collision)
    {
        //If that object was an enemy
        if (collision.gameObject.CompareTag("Enemy"))
        {
            //Kll the player and add the losing text 
            Destroy(gameObject);
            endText.text = $"You Lost. Final Score: {score}";
        }
    }

    //When something collides with the player or the player collides with something that is a trigger object
    void OnTriggerEnter(Collider other)
    {
        //Check if the object can be picked up
        if (other.gameObject.CompareTag("PickUp"))
        {
            //If it can, make it picked up by removing it from the screen
            other.gameObject.SetActive(false);
            score += 1; //Increase the score by 1
            SetScoreText(); //Update score on the screen
        }
    }
}

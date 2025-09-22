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
    float timer = 60.0f; //How much time the player has to win
    public TextMeshProUGUI timerText; //Text that shows how much time the player has
    //Menu
    public GameObject menu;
    public TextMeshProUGUI menuText;
    bool gameEnded = false; //Keep track of if the game has ended

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Get rigid body of the player
        rb = GetComponent<Rigidbody>();
        //Set the score
        SetScoreText();
        //Hide the menu
        //menu.SetActive(false);
    }

    //When player input is detected, move
    void OnMove(InputValue MovementValue)
    {
        //Convert input into vector 2 for movement and get x and y components
        Vector2 movementVector = MovementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }
    /*
    //When the player pauses/resume the game
    void OnPause()
    {
        //Don't pause/resume at the end of the game
        if (gameEnded)
        {
            return;
        }
        if(Time.timeScale == 1)
        {
            //If the game wasn't paused, pause it
            Time.timeScale = 0;        
        }
        else
        {
            //If it was paused, unpause it
            Time.timeScale = 1;
        }
        //Make the menu appear/disappear
        restartButton.SetActive(!restartButton.activeSelf);
        quitButton.SetActive(!quitButton.activeSelf);
    }*/

    //Set the scoreText to the score
    void SetScoreText()
    {
        scoreText.text = $"Score: {score}";
        //Check if there are any more pickups to collect and if the game has not ended
        if(GameObject.FindGameObjectWithTag("PickUp"))
        {
            return; //If there are, return
        }
        //If there are no more pickups to collect, end the game because the player won
        EndTheGame(1);
    }

    //Called every fix frame rat
    void FixedUpdate()
    {
        //Take away time and update the timer on the screen
        timer -= Time.deltaTime;
        timerText.text = $"Time Left: {MathF.Floor(timer % 60)}";
        //Check if the timer has run out
        if (timer <= 0)
        {
            //If it has, end the game because they ran out of time
            EndTheGame(0);
        }
        //Create a Vector3D using the x and y inputs and add a force that makes the player move on that vector
        Vector3 movement = new Vector3(movementX, 0.0f, movementY); //Unity automatically handles the reversed z axis
        rb.AddForce(movement*speed);
    }

    //When something collides with the player of the player collides with something that is a phyiscal object
    private void OnCollisionEnter(Collision collision)
    {
        //If that object was an enemy
        if (collision.gameObject.CompareTag("Enemy") && score > 0)
        {
            //Steal a point from the score
            score -= 1;
            SetScoreText();
            //This doesn't happen if the score is below 0. I'm not that cruel
        }
    }

    //When something collides with the player or the player collides with something that is a trigger object
    void OnTriggerEnter(Collider other)
    {
        //Check if the object can be picked up
        if (other.gameObject.CompareTag("PickUp"))
        {
            //If it can, make it picked up by removing it from the screen, adding one to the score, and updating the score text
            other.gameObject.SetActive(false);
            score += 1;
            SetScoreText();
        }
    }

    //End the game
    void EndTheGame(int ending)
    {
        //End the game
        gameEnded = true;
        //Check what ending the player got
        if(ending == 1)
        {
            //If they got the one where they won, tell them and get rid of all the enemies
            menuText.text = $"You won! Final Score: {score}";
            //Get rid of all the enemies
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
            for (int i = 0; i < enemies.Length; i++)
            {
                GameObject.Destroy(enemies[i]);
            }
        }
        else
        {
            //If they ran out of time, tell them
            menuText.text = $"Time's up! Final Score: {score}";
        }
        //Make the end menu appear and pause the game
        menu.SetActive(true);
        Time.timeScale = 0;
    }
}

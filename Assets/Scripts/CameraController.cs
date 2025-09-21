using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject player; //The player the camera will follow
    private Vector3 offset; //Offset the camera is from the player
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Get the offset using the camera's and player's positions
        offset = transform.position - player.transform.position;
    }

    // Update is called once per frame after all update functions
    void LateUpdate()
    {
        //Maintain the same offset from the player by editing the camera's position
        transform.position = player.transform.position + offset;
    }
}

using UnityEngine;

public class Rotator : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        //Rotate the object within the amount of time that has passed since the last update
        transform.Rotate(new Vector3(15, 30, 45)*Time.deltaTime);
    }
}

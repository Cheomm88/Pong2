using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    [SerializeField]
    KeyCode directionUp, directionDown;
    [SerializeField]
    float speed = 2f;
    

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(directionUp))
        {
            transform.position += Vector3.up * Time.deltaTime * speed;
        }
        else if (Input.GetKey(directionDown))
        {
            transform.position += Vector3.down * Time.deltaTime * speed;

        }
    }
}

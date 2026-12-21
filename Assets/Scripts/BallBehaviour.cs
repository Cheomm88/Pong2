using UnityEngine;

public class BallBehaviour : MonoBehaviour
{

    [SerializeField]
    ScoreManger scoreManger;
    float originalSpeed;
    [SerializeField]
    float speed = 2.0f;
    [SerializeField]
    float incrementSpeed = 0.5f;
    [SerializeField]
    float maxBallSpeed = 60f;

    public AudioClip audioClip;
    public AudioSource audioSource;

    Vector3 direction = Vector3.right;
    void Start()
    {
        originalSpeed = speed;
        LanzarPelota();
    }

    void LanzarPelota()
    {
        speed = originalSpeed;
        transform.position = Vector3.up;
        direction = Vector3.zero;
 
        if (Random.Range(0.0f, 1.0f) > 0.5f)
        {
            direction = Vector3.left;
        }
        else
        {
            direction = Vector3.right;
        }

        if (Random.Range(0.0f, 1.0f) > 0.5f)
        {
            direction += Vector3.up;
        }
        else
        {
            direction += Vector3.down;
        }
    }

    void Update()
    {
        transform.position += direction * Time.deltaTime * speed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("PaddlePlayer"))
        {
            direction.x = direction.x * -1f;

            if (speed < maxBallSpeed) {
                speed += incrementSpeed;
            }            
        }
        else if (collision.gameObject.CompareTag("Border"))
        {
            direction.y = direction.y * -1f;
        }

        audioSource.PlayOneShot(audioClip);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Porteria1"))
        {
            LanzarPelota();
            scoreManger.PlayerTwoScores();

        }
        else if (other.CompareTag("Porteria2"))
        {
            LanzarPelota();
            scoreManger.PlayerOneScores();
        }
    }
}

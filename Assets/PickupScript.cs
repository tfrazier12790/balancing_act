using UnityEngine;

public class PickupScript : MonoBehaviour
{
    [SerializeField] GameObject gameController;
    private void Start()
    {
        gameController = GameObject.FindGameObjectWithTag("GameController");
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Trigger Enter");
        if (collision.gameObject.CompareTag("Player"))
        {
            GetComponent<AudioSource>().Play();
            gameController.GetComponent<GameControllerScript>().AddToScore(200);
        }
    }
}

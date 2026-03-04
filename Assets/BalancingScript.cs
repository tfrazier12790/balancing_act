using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class BalancingScript : MonoBehaviour
{
    [SerializeField] GameObject gameController;
    [SerializeField] Transform balancePoint;
    [SerializeField] List<Sprite> sprites;
    [SerializeField] GameObject player;
    [SerializeField] PlayerScript playerScript;

    [SerializeField] float currentAngle = 0f;
    [SerializeField] float inputStrength = 50f;
    [SerializeField] float gravityStrength = 10f;

    [SerializeField] SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        do { currentAngle = Random.Range(-1f, 2f); } while (currentAngle == 0f);
    }

    void Update()
    {
        if (GameControllerScript.GameState != GameState.GAMEOVER)
        {
            transform.position = balancePoint.position;

            float input = 0;
            if (!playerScript.againstWall)
            {
                input = Input.GetAxis("Horizontal");
            }
            currentAngle += input * inputStrength * Time.deltaTime;
            float gravityForce = Mathf.Sin(currentAngle * Mathf.Deg2Rad) * gravityStrength;
            currentAngle += gravityForce * Time.deltaTime;

            if (Mathf.Abs(currentAngle) > 90)
            {
                gameController.GetComponent<GameControllerScript>().EndGame();
            }

            float stepSize = 7.5f;
            int index = Mathf.Clamp(Mathf.RoundToInt(Mathf.Abs(currentAngle) / stepSize), 0, sprites.Count - 1);
            spriteRenderer.sprite = sprites[index];

            if (currentAngle < 0)
            {
                spriteRenderer.flipX = false;
            }
            else if (currentAngle > 0)
            {
                spriteRenderer.flipX = true;
            }
        }
    }

    public void ResetStick()
    {
        transform.position = new Vector3(0f, -2.7f, 0f);
        transform.eulerAngles = Vector3.zero;
        do { currentAngle = Random.Range(-1f, 2f); } while (currentAngle == 0f);
    }
}

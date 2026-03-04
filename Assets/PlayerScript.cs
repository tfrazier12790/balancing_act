using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] GameObject gameController;
    public bool againstWall = false;

    void Update()
    {
        float input = Input.GetAxisRaw("Horizontal");
        transform.position += new Vector3(input, 0, 0) * speed * Time.deltaTime;

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -6.5f, 6.5f);
        transform.position = pos;

        if (Mathf.Approximately(transform.position.x, -6.5f) || Mathf.Approximately(transform.position.x, 6.5f))
        {
            againstWall = true;
        } else
        {
            againstWall = false;
        }
    }

    public void ResetPlayer()
    {
        transform.position = new Vector3(0, -3, 0);
    }
}

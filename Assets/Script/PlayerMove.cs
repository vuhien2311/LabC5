using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed = 5;

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        transform.Translate(new Vector3(x, y, 0) * speed * Time.deltaTime);
    }
}

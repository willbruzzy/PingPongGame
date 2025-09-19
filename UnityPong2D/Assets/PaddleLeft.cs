using UnityEngine;

public class PaddleLeft : MonoBehaviour
{
    public float speed = 10f;
    public KeyCode upKey = KeyCode.UpArrow;
    public KeyCode downKey = KeyCode.DownArrow;

    float topBound = 4.2f;
    float bottomBound = -4.2f;

    void Update()
    {
        float dir = 0f;
        if (Input.GetKey(upKey)) dir = 1f;
        else if (Input.GetKey(downKey)) dir = -1f;

        Vector3 pos = transform.position + Vector3.up * dir * speed * Time.deltaTime;
        pos.y = Mathf.Clamp(pos.y, bottomBound, topBound);
        transform.position = pos;

        // inside Update(), after you compute 'pos'
        pos.y = Mathf.Clamp(pos.y, bottomBound, topBound);
        pos.z = 0f;                 // <- keep paddles on camera plane
        transform.position = pos;
    }
}
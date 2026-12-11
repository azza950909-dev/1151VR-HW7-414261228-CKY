using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float xLimit = 5f;
    public float zLimit = 5f;

    void Update()
    {
        if (GameDirector.Instance != null && GameDirector.Instance.IsGameOver)
        return;
        float h = Input.GetAxis("Horizontal"); // A/D 或左右方向鍵
        float v = Input.GetAxis("Vertical");   // W/S 或上下方向鍵

        Vector3 move = new Vector3(h, 0f, v) * moveSpeed * Time.deltaTime;
        transform.Translate(move, Space.World);

        // 限制移動範圍，避免掉出地板
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -xLimit, xLimit);
        pos.z = Mathf.Clamp(pos.z, -zLimit, zLimit);
        transform.position = pos;
    }
}
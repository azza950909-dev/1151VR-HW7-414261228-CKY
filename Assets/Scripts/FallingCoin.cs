using UnityEngine;

public class FallingCoin : MonoBehaviour
{
    public int value = 1000;          // 金幣1000、銀幣100、銅幣10
    public float fallSpeed = 5f;      // 掉落速度
    public float destroyY = -2f;      // 掉出畫面底線就銷毀
    public float rotateSpeed = 90f;   // 3D自轉速度

    private bool isInitialized = false;

    public void Initialize(float speed)
    {
        fallSpeed = speed;
        isInitialized = true;
    }

    void Update()
    {
        // 如果遊戲已經結束，就停止掉落與旋轉
        if (GameDirector.Instance != null && GameDirector.Instance.IsGameOver)
            return;

        if (!isInitialized)
        {
            // 若直接放在場景測試，也能正常運作
        }

        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime, Space.World);

        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (GameDirector.Instance != null && GameDirector.Instance.IsGameOver)
            return;

        if (other.transform.root.CompareTag("Player"))
        {
            if (GameDirector.Instance != null)
            {
                GameDirector.Instance.AddMoney(value);
            }
            else
            {
                Debug.Log($"接到硬幣！價值：{value}");
            }

            Destroy(gameObject);
        }
    }
}
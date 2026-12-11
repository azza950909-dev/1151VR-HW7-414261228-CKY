using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [System.Serializable]
    public struct CoinSpawnConfig
    {
        public string label;          // 方便在 Inspector 辨識（如 Gold / Silver / Copper）
        public GameObject prefab;     // 對應的 Prefab
        [Min(0f)]
        public float rate;            // 出現權重/機率（例如 10、30、60）
    }

    [Header("掉落物設定")]
    public CoinSpawnConfig[] coinConfigs;

    [Header("生成參數")]
    [Min(0.05f)]
    public float interval = 1.0f;     // 每隔幾秒產生一個物件 (Interval)
    public float speed = 5.0f;        // 掉落速度 (Speed)

    [Header("隨機生成範圍")]
    public float spawnY = 8.0f;       // 產生高度
    public float minX = -4.0f;      // 左右隨機範圍最小值
    public float maxX = 4.0f;       // 左右隨機範圍最大值
    public float minZ = -2.0f;      // 前後隨機範圍最小值（若只走左右可設同值）
    public float maxZ = 2.0f;       // 前後隨機範圍最大值

    private float timer = 0f;

    void Update()
    {
        if (GameDirector.Instance != null && GameDirector.Instance.IsGameOver)
            return;

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            SpawnCoin();
        }
    }

    private void SpawnCoin()
    {
        GameObject selectedPrefab = PickCoinPrefabByRate();
        if (selectedPrefab == null) return;

        float randomX = Random.Range(minX, maxX);
        float randomZ = Random.Range(minZ, maxZ);
        Vector3 spawnPos = new Vector3(randomX, spawnY, randomZ);

        GameObject coinObj = Instantiate(selectedPrefab, spawnPos, Quaternion.identity);

        FallingCoin coinScript = coinObj.GetComponent<FallingCoin>();
        if (coinScript != null)
        {
            coinScript.Initialize(speed);
        }
    }

    private GameObject PickCoinPrefabByRate()
    {
        if (coinConfigs == null || coinConfigs.Length == 0) return null;

        float totalRate = 0f;
        foreach (var cfg in coinConfigs)
        {
            if (cfg.prefab != null && cfg.rate > 0f)
            {
                totalRate += cfg.rate;
            }
        }

        if (totalRate <= 0f) return null;

        float roll = Random.Range(0f, totalRate);
        float cumulative = 0f;

        foreach (var cfg in coinConfigs)
        {
            if (cfg.prefab == null || cfg.rate <= 0f) continue;

            cumulative += cfg.rate;
            if (roll <= cumulative)
            {
                return cfg.prefab;
            }
        }

        return null;
    }
}
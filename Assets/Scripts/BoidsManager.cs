
using System.Collections.Generic;
using UnityEngine;

public class BoidsManager : MonoBehaviour
{
    [Header("鸟群生成设置")]
    public GameObject birdPrefab;
    public int birdCount = 60;
    public float spawnRadius = 15f;

    [Header("活动范围")]
    public float boundsRadius = 25f;
    public float heightVariation = 4f;

    // 保存所有鸟
    public List<BoidAgent> Agents { get; private set; }
        = new List<BoidAgent>();

    void Start()
    {
        GenerateBirds();
    }

    void GenerateBirds()
    {
        if (birdPrefab == null)
        {
            Debug.LogError("请在Inspector中设置Bird Prefab！");
            return;
        }

        for (int i = 0; i < birdCount; i++)
        {
            Vector2 randomPos =
                Random.insideUnitCircle * spawnRadius;

            Vector3 position = transform.position +
                new Vector3(
                    randomPos.x,
                    Random.Range(-heightVariation, heightVariation),
                    randomPos.y
                );

            GameObject bird = Instantiate(
                birdPrefab,
                position,
                Quaternion.identity
            );

            BoidAgent agent = bird.GetComponent<BoidAgent>();

            if (agent != null)
            {
                agent.Initialize(this);
                Agents.Add(agent);
            }
            else
            {
                Debug.LogError("Bird Prefab缺少BoidAgent脚本！");
            }
        }
    }
}

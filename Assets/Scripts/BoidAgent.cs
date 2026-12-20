
using UnityEngine;

public class BoidAgent : MonoBehaviour
{
    [Header("运动参数")]
    public float maxSpeed = 6f;
    public float maxSteerForce = 3f;

    [Header("感知范围")]
    public float perceptionRadius = 8f;
    public float separationRadius = 2.5f;

    [Header("行为权重")]
    public float separationWeight = 2.0f;
    public float alignmentWeight = 1.0f;
    public float cohesionWeight = 1.0f;
    public float boundaryWeight = 2.0f;

    private BoidsManager manager;

    // 当前运动速度
    private Vector3 velocity;

    public void Initialize(BoidsManager owner)
    {
        manager = owner;

        Vector3 direction = new Vector3(
            Random.Range(-1f, 1f),
            Random.Range(-0.3f, 0.3f),
            Random.Range(-1f, 1f)
        ).normalized;

        velocity = direction * maxSpeed;
    }

    void Update()
    {
        if (manager == null) return;

        Vector3 separation = Vector3.zero;
        Vector3 alignment = Vector3.zero;
        Vector3 center = Vector3.zero;

        int neighborCount = 0;
        int separationCount = 0;

        // 遍历其他鸟，寻找邻居
        foreach (BoidAgent other in manager.Agents)
        {
            if (other == this) continue;

            Vector3 offset =
                other.transform.position - transform.position;

            float distance = offset.magnitude;

            // 邻居感知
            if (distance < perceptionRadius)
            {
                alignment += other.velocity;
                center += other.transform.position;
                neighborCount++;
            }

            // 分离行为
            if (distance < separationRadius && distance > 0.001f)
            {
                separation -= offset /
                    Mathf.Max(distance * distance, 0.01f);

                separationCount++;
            }
        }

        Vector3 steering = Vector3.zero;

        // 规则1：分离
        if (separationCount > 0)
        {
            steering += separation.normalized *
                separationWeight;
        }

        // 规则2：对齐
        if (neighborCount > 0)
        {
            alignment /= neighborCount;

            Vector3 alignForce =
                alignment.normalized - velocity.normalized;

            steering += alignForce * alignmentWeight;
        }

        // 规则3：凝聚
        if (neighborCount > 0)
        {
            center /= neighborCount;

            Vector3 direction =
                (center - transform.position).normalized;

            Vector3 cohesionForce =
                direction - velocity.normalized;

            steering += cohesionForce * cohesionWeight;
        }

        // 边界控制，防止鸟群无限飞远
        Vector3 fromCenter =
            transform.position - manager.transform.position;

        float distanceFromCenter = fromCenter.magnitude;

        if (distanceFromCenter > manager.boundsRadius * 0.8f)
        {
            Vector3 returnDirection =
                -fromCenter.normalized;

            steering += returnDirection * boundaryWeight;
        }

        // 限制转向力度
        steering = Vector3.ClampMagnitude(
            steering, maxSteerForce
        );

        // 更新速度
        velocity += steering * Time.deltaTime;

        velocity = Vector3.ClampMagnitude(velocity, maxSpeed);

        // 更新位置
        transform.position += velocity * Time.deltaTime;

        // 让鸟头朝向运动方向
        if (velocity.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(velocity),
                5f * Time.deltaTime
            );
        }
    }
}

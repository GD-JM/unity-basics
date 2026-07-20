using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CharacterMovePlayer : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [SerializeField] Transform targetTransform;
    float distance = Vector3.Distance(transform.position, targetTransform.position);
    Vector3 direction =
    targetTransform.position - transform.position;

  

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

  
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetTransform.position, moveSpeed * Time.deltaTime);

        if (distance.magnitude > followDistance) // 거리가 followDistace 보다 크면 이동한다.
        {
            transform.position = Vector3.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
        }
    }

}

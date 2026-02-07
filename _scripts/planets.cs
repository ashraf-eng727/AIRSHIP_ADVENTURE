using UnityEngine;

public class planets : MonoBehaviour
{
    [SerializeField] float _moveSpeed = 3f;
    [SerializeField] float _lifeCycle = 12f;

    void Start()
    {
         Destroy(gameObject, _lifeCycle);
    }
    void Update()
    {
        transform.Translate(Vector2.left * _moveSpeed * Time.deltaTime);
    }
}

using UnityEngine;

public class RotateSphere : MonoBehaviour
{
    // Скорость вращения (можно менять прямо в Unity)
    public float rotationSpeed = 100f;

    void Update()
    {
        // Вращаем объект. 
        // Vector3.up означает вращение вокруг оси Y (как волчок).
        // Time.deltaTime нужен, чтобы скорость была одинаковой на любых компьютерах.
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }
}
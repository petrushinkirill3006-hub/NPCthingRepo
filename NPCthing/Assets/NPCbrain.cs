using UnityEngine;

public class NPC : MonoBehaviour
{
    //здоровье нпс
    public int health = 5;

    //уровень нпс
    public int level = 1;

    //скорость нпс
    public float speed = 1.2f;
    
    void Start()
    {
        

        //здоровье+уровень нпс
        health = health + level;

        //пишет в консоль финальное здоровье
        print(health);
    }

    void Update()
    {
        Vector3 newPosition = transform.position;
        newPosition.z += speed * Time.deltaTime;
        transform.position = newPosition;

    }
}

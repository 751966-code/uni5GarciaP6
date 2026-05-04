using UnityEngine;

public class Target : MonoBehaviour
{
    private Rigidbody targetRb;
    private float minSpped = 12;
    private float maxSpped = 16;
    private float maxTorque = 10;
    private float xRange = 4;
    private float ySpawnPos = -6;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetRb = GetComponent<Rigidbody>();

        targetRb.AddForce(RandomForce() ForceMode.Impulse);
        targetRb.AddTorque(RandomTorque(), RandomTorque(), ForceMode.Impulse);

        transform.position = RandomSpwanPos(); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

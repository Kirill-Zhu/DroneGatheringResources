using UnityEngine;


[CreateAssetMenu(fileName = "General Parameters", menuName = "Custom/ General Parameters")]
public class GeneralParameters: ScriptableObject
{
    public float GatheringDronesSpeed=5;
    public float MaxDronesCount = 10;
    public float GatheringDroneStorage = 10;

    public float ResourcesSpawnRate = 2;
    public void ChangeDronesSpeed(float speed) {
        GatheringDronesSpeed = speed;   
    }
}

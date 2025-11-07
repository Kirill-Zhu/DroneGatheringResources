using UnityEngine;
using Zenject;

public class GatheringDroneMonoinstaller : MonoInstaller
{
  
    [SerializeField] private GatheringDrone _gatheringDronePrefab;
    public override void InstallBindings()
    {
        BindDronesFactory();
    }
    private void BindDronesFactory() {
        Container.BindFactory<
            float,
            FractionColor,
            Vector3,
            GatheringDroneManager,
            GatheringDrone,
            GatheringDrone.Factory>().
            FromComponentInNewPrefab(_gatheringDronePrefab);
    }
}
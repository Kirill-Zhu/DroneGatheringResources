using UnityEngine;
using Zenject;

public class ResourcesManagmentMonoinstaller : MonoInstaller
{
    [SerializeField] private ResourcesManager _resourcesMaanger;
    [SerializeField] private Resource _minePrefab;
    public override void InstallBindings()
    {
        Container.BindInstance<ResourcesManager>(_resourcesMaanger).AsSingle().NonLazy();
        Container.BindFactory<ResourceType,Resource, Resource.Factory>().FromComponentInNewPrefab(_minePrefab);
    }
}
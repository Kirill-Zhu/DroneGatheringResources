using UnityEngine;
using Zenject;

public class Resource : MonoBehaviour, IResource {
    public ResourceType ResourceType {
        get { return _resourceType; }
        set { }
    }
    [SerializeField] private ResourceType _resourceType;

    [SerializeField] private ResourcesManager _resourceManager;
    
    [Inject] 
    private void Construct(ResourceType resourceType, ResourcesManager resourceManager) {
        _resourceType = resourceType;
        _resourceManager = resourceManager;
    }
    [ContextMenu("Destroy mine")]
    public void DestroyMine() {
        _resourceManager.DestroyResourceMine(this);
    }
   
    public class Factory : PlaceholderFactory<ResourceType,Resource> { }
}

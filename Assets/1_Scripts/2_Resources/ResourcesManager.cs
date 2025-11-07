using System.Collections.Generic;
using System;
using UnityEngine;
using Zenject;
using UnityEditor;
using UnityEngine.UI;
public class ResourcesManager : MonoBehaviour
{
    [SerializeField] private int _spawnRate;
    private float _spawnTimer = default;
    public List<Resource> ResourcesOnMap=>_resourceMinesOnMap;
    [SerializeField] private List<Resource> _resourceMinesOnMap;
    public List<Resource> NonOccupiedResources=>_nonOccupiedResources;
    [SerializeField] private List<Resource> _nonOccupiedResources;

    [SerializeField] private int _startResourcesCount = 15;

    [SerializeField] private Slider _spawnRateSlider;
    private Resource.Factory _factory;
    private UIManager _UImanager;
    private GameManager _gameManager;
    [Inject]
    private void Construct(Resource.Factory factory, UIManager UImanager, GameManager gameManager) {
        _factory = factory;
        _UImanager = UImanager;
        _gameManager = gameManager;
    }
    private void Start() {
        for (int i = 0; i < _startResourcesCount; i++)
            CreateRandomResourceMine();
        _spawnRateSlider.value = _spawnRate;
        _spawnRateSlider.onValueChanged.AddListener(ChangeSapwnRate);

    }
    private void FixedUpdate() {
        SpawningResuorces();
    }
    public void ChangeSapwnRate(float rate) {
        _spawnRate = (int)rate;
    }
    private void SpawningResuorces() {
        _spawnTimer += Time.fixedDeltaTime * _spawnRate;
        if (_spawnTimer >= 1) {
            _spawnTimer = 0;
            CreateRandomResourceMine();
        }
    }
    [ContextMenu("CreateRandomMine")]
    public void CreateRandomResourceMine() {
        int rasourcesCount = Enum.GetNames(typeof(ResourceType)).Length;
        int random = UnityEngine.Random.Range(0, rasourcesCount);

        Vector3 randomPos = new Vector3(
            UnityEngine.Random.Range(-10, 10), 
            0,
            UnityEngine.Random.Range(-10, 10));

        CreateMine((ResourceType)random, randomPos);
    }
    public void CreateMine(ResourceType type, Vector3 pos) {
        Resource mine = _factory.Create(type);
        AddResourceMine(mine);
        mine.gameObject.transform.position = pos;
    }
    public void DestroyResourceMine(Resource resource) {
       _resourceMinesOnMap.Remove(resource);
        Destroy(resource.gameObject);
    }
    private void AddResourceMine(Resource resource) {
        _resourceMinesOnMap.Add(resource);
        _nonOccupiedResources.Add(resource);
    }
    public void OccupieResourceMine(int index) {
         _nonOccupiedResources.RemoveAt(index);
    }
    public void DeoccupieResourceMine(Resource resource) {
        _nonOccupiedResources.Add(resource);
    }
}
public interface IResource {
    public ResourceType ResourceType { get ; set; }
}
[Flags]
public enum ResourceType {
    none = 0,   
    Oak = 1<<0,
    Silver = 1<<1,
    Gold = 1<<2,    
}
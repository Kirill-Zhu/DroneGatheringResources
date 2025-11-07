using TMPro;
using UnityEngine;
using Zenject;

public class FractionStorage : MonoBehaviour
{
    private float _totalReurces = default;
    [SerializeField] private TextMeshProUGUI _resourcesStored;

    [Inject]
    private GameManager _gameManager;
    public void AddResources() {
        _totalReurces += _gameManager.GeneralParameters.GatheringDroneStorage;
        _resourcesStored.text = _totalReurces.ToString();
    }
    public void AddResources(float resources) {
        _totalReurces += resources;
        _resourcesStored.text = _totalReurces.ToString();
    }
}

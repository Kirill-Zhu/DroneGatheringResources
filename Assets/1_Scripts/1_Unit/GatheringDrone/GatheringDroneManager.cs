using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using System.Threading.Tasks;
using UnityEngine.EventSystems;
public class GatheringDroneManager : MonoBehaviour
{
    [SerializeField] FractionColor _fractionColor;
    public FractionStorage fractionStorage => _fractionStorage;
    [SerializeField] FractionStorage _fractionStorage;
    [SerializeField] private Vector3 _spawnPos;
    public Stack<GatheringDrone> dronesOnMap => _dronesOnMap;
    private Stack<GatheringDrone> _dronesOnMap = new Stack<GatheringDrone>();
    private GatheringDrone.Factory _factory;
    [SerializeField] private UIManager _UIManager;
    [SerializeField] private GameManager _gameManager;

    [SerializeField] private Slider _countSlider;
    [SerializeField] private Slider _speedSlider;

    private bool _isBusy = false;   
    [Inject]
    private void Construct(GatheringDrone.Factory factory, UIManager UImanager, GameManager gameManager) {
        _factory = factory;
        _UIManager = UImanager;
        _gameManager = gameManager;
    }

    private void Start() {
        _countSlider.maxValue = _gameManager.GeneralParameters.MaxDronesCount;
       // _countSlider.onValueChanged.AddListener(SetDronesCount);

        SetDronesSpeed(_gameManager.GeneralParameters.GatheringDronesSpeed);
        _speedSlider.value = _gameManager.GeneralParameters.GatheringDronesSpeed;
 
        _speedSlider.onValueChanged.AddListener(SetDronesSpeed);
        _speedSlider.onValueChanged.AddListener(_gameManager.GeneralParameters.ChangeDronesSpeed);

    }
 

    [ContextMenu("Create drone")]
    public void CreateDrone() {
        if (dronesOnMap.Count >= _gameManager.GeneralParameters.MaxDronesCount)
            return;

        GatheringDrone drone = _factory.Create(_gameManager.GeneralParameters.GatheringDronesSpeed, _fractionColor, _spawnPos, this);
        drone.GoToNearestMine();
        _dronesOnMap.Push(drone);
        _UIManager.AddDrone(_fractionColor);
        
        Debug.Log(_fractionColor + " Drones On Map :"+_dronesOnMap.Count);
    }
    [ContextMenu("Desttoy Drone")]
    public void DestroyDrone() {
        if (_dronesOnMap.Count <= 0) return;


        GatheringDrone drone = _dronesOnMap.Pop();
        drone.DestroyDrone();
        _UIManager.RemoveDrone(_fractionColor);

        Debug.Log(_fractionColor + " Drones On Map :" + _dronesOnMap.Count);
    }

    public async void SetDronesCount(float dronesCount) {

        if (_isBusy) return;

        _isBusy = true;

        int currentDronesCount = _dronesOnMap.Count;
      

        int difference = currentDronesCount - (int)dronesCount;
        if (difference < 0) {
            difference = Mathf.Abs(difference);
            for (int i = 0; i < difference; i++) {
                if (currentDronesCount == (int)dronesCount) return;
                CreateDrone();
                await Task.Delay(100);  
            }
            _isBusy = false;
            return;
        }
        if (difference > 0) {

            for (int i = 0; i < difference; i++) {
                DestroyDrone();
                
            }
            _isBusy = false;
            return;
        }
        _isBusy = false;
    }
    public void SetDronesSpeed(float speed) {
        foreach(var drone in _dronesOnMap) {
            drone.SetMoveSpeed(speed);
        }
    }
    public void ShowPathWay(bool show) {
        foreach(var drone in _dronesOnMap) {
            drone.ShowPathWay(show);
        }
    }
    private void OnDrawGizmos() {
        switch (_fractionColor) {
            case FractionColor.Blue: {
                    Gizmos.color = Color.blue;
                    break;
            }
            case FractionColor.Red: {
                    Gizmos.color = Color.red;
                    break;
            }
        }
        Gizmos.DrawCube(_spawnPos, new Vector3(1,1,1));
    }

   
}
public enum FractionColor {
    Red,
    Blue
}
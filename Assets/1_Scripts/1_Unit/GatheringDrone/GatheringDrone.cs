using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using Zenject;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEditorInternal;

public class GatheringDrone : Unit
{
    //------------StatusImages idle 0, move 1, gathering 2, storing 3
    [SerializeField] private float _goods = 0;
    [SerializeField] private float _storingGoodsModifier = 1;
    [SerializeField] private float _maxStoringGoods = 10;
    [SerializeField] private float _stoppingDistance = 1.5f;
    [SerializeField] private float _baseStoppintDistance = 3;
    
    private NativeArray<float> _goodsArray;
    private NativeArray<Vector3> _minesPosArray;
    private NativeArray<int> _occuiedMineIndex;
    private JobHandle _jobHandle;
    private JobHandle _JobHandleNearestMine;
    private System.Collections.IEnumerator _findNearestMineCoroutine;

    [SerializeField] private Vector3 _basePos;
    [SerializeField] private FractionColor _fractionColor;
    [SerializeField] private Vector3 _spawnPos;
    [SerializeField] private ResourcesManager _resourcesManager;
    [SerializeField] private GatheringDroneManager _droneManager;//-----Зарефакторить посиск ближайшей шахты через манагер
    private FractionStorage _fractionStorage;

    private Vector3 _nearestMine;
    public  Resource OccupiedMine => _occupiedMine;
    private Resource _occupiedMine;
    [Inject]
    private void Construct(float speed, FractionColor fractionColor,Vector3 spawnPos,ResourcesManager resourcesManager, GatheringDroneManager droneManager) {
        _moveSpeed = speed;
        _fractionColor = fractionColor;
        _spawnPos = spawnPos;
        _resourcesManager = resourcesManager;
        _droneManager = droneManager;
    }
    protected override void Awake() {
        base.Awake();
        _goodsArray = new NativeArray<float>(1, Allocator.Persistent);
        _occuiedMineIndex = new NativeArray<int>(1, Allocator.Persistent);
        _fractionStorage = _droneManager.fractionStorage;
        _basePos = _fractionStorage.transform.position;
    }
    protected override void Start() {
      
        MoveToSapwnPos(_spawnPos);
        SetMaterialColor(_fractionColor);
        Debug.Log("Gathering Drone is" + _droneManager.dronesOnMap.Count);
    }
    private void LateUpdate() {
        _jobHandle.Complete();
        _goods = _goodsArray[0];
        
    }

    [ContextMenu("Set Gathering state")]
    public void SetGatheringState() {
        _state = null;
        _state = Gathering;
        SetStateImage(2);
    }
    
    public void Gathering() {
        Debug.Log("Gatheritg");
        if (_occupiedMine == null) {
            GoToNearestMine();
            return;
        }

        GatheringJob job = new GatheringJob {
            goods = _goodsArray,
            storingGoodsModifier = _storingGoodsModifier,
            maxStoringGoods = _maxStoringGoods,
            DeltaTime = Time.deltaTime

        };
        _jobHandle = job.Schedule();
        JobHandle.ScheduleBatchedJobs();
        if (_goods >= _maxStoringGoods) {
            GoToBase();
            _resourcesManager.DestroyResourceMine(_occupiedMine);
        }
    }

    [ContextMenu("Go To base")]
    private void GoToBase() {
        GoToPoint(_basePos);
        _state += CheckForBase;
    }
    private void CheckForBase() {
        if (Vector3.Distance(transform.position, _basePos) < _baseStoppintDistance) {
            SetStoringState();
            StopMove();
        }
    }
    [ContextMenu("Go to nearest mine")]
    public void GoToNearestMine() {
        Debug.Log("Go to nearest mine");
        _state = null;
        _findNearestMineCoroutine = null;
        _findNearestMineCoroutine = FindNearestMineAndOccupieIt(_resourcesManager.NonOccupiedResources);
        StartCoroutine(_findNearestMineCoroutine);
    }
    
    private System.Collections.IEnumerator FindNearestMineAndOccupieIt(List<Resource> nonOccupiedResourcesList) {
   
        if (nonOccupiedResourcesList.Count == 0) {
            yield return new WaitForSeconds(1);
            _findNearestMineCoroutine = null;
            _findNearestMineCoroutine = FindNearestMineAndOccupieIt(nonOccupiedResourcesList);
            StartCoroutine(_findNearestMineCoroutine);
            yield break;

        }
        _minesPosArray = new NativeArray<Vector3>(nonOccupiedResourcesList.Count, Allocator.TempJob);

        for (int i = 0; i < nonOccupiedResourcesList.Count; i++) {
            try { 
             _minesPosArray[i] = nonOccupiedResourcesList[i].transform.position;//Тут протечка памяти была
            }
            catch { }
        }
        FindNearesMineJob findNearesJob = new FindNearesMineJob() {
            dronePos = transform.position,
            MinesPositions = _minesPosArray,
            occupiedIndexArray = _occuiedMineIndex,
        };
        _JobHandleNearestMine = findNearesJob.Schedule();

        while (!_JobHandleNearestMine.IsCompleted) {
            yield return new WaitForSeconds(0.1f);
        }
        _JobHandleNearestMine.Complete();

        _nearestMine = _minesPosArray[0];//ЗАкидываю в 0 индекс ближайющую шахту

        try { 
             _occupiedMine = nonOccupiedResourcesList[_occuiedMineIndex[0]];
        }
        catch {
            Debug.Log("Started new corotine");
              _findNearestMineCoroutine = null;
              _findNearestMineCoroutine = FindNearestMineAndOccupieIt(_resourcesManager.NonOccupiedResources);
              StartCoroutine(_findNearestMineCoroutine);
              yield break;
        }
        _resourcesManager.OccupieResourceMine(_occuiedMineIndex[0]);
        //Debug.Log("Occupied index is :" + _occuiedMineIndex[0]);
       
        GoToPoint(_nearestMine);
        _state += ChekForMine;
        _JobHandleNearestMine = _minesPosArray.Dispose(_JobHandleNearestMine);  
        yield return null;
    }
    private void ChekForMine() {
        if (Vector3.Distance(transform.position, _nearestMine) <= _stoppingDistance) {
            SetGatheringState();
            StopMove();
        }
        Debug.Log("cheking for mine");
    }
    public virtual void SetStoringState() {
        _state = null;
        _state = Storing;
        SetStateImage(3);
    }

    public void Storing() {
        Debug.Log("Storing");
        StoringJob job = new StoringJob {
            goods = _goodsArray,
            storingGoodsModifier = _storingGoodsModifier,
            maxStoringGoods = _maxStoringGoods,
            DeltaTime = Time.deltaTime

        };
        _jobHandle = job.Schedule();
        JobHandle.ScheduleBatchedJobs();
        if (_goods <= 0) {
            _fractionStorage.AddResources();
            GoToNearestMine();
        }
    }
   
    protected override void Idle() {
        CheckForObjectives();
    }
    private void CheckForObjectives() {
        if(_goods<_maxStoringGoods) 
            GoToNearestMine();
        if (_goods >= _maxStoringGoods)
            GoToBase();
    }

    public async void DestroyDrone() {
        if(_occupiedMine!=null) 
            _resourcesManager.DeoccupieResourceMine(_occupiedMine);

        StopAllCoroutines();
        _jobHandle.Complete();
        _JobHandleNearestMine.Complete();
        await Task.Delay(100);//Утечки памяти
        Destroy(this.gameObject);
    }
    public partial struct GatheringJob : IJob {

        public NativeArray<float> goods;
        public float storingGoodsModifier;
        public float maxStoringGoods;
        public float DeltaTime;
        public void Execute() {

            goods[0] += DeltaTime * storingGoodsModifier;
            if (goods[0] > maxStoringGoods)
                goods[0] = maxStoringGoods;

        }
    }
    public partial struct StoringJob : IJob {
        public NativeArray<float> goods;    
        public float storingGoodsModifier;
        public float maxStoringGoods;
        public float DeltaTime; 
        public void Execute() {
            goods[0] -= DeltaTime * storingGoodsModifier;

            if (goods[0] <= 0 )
                goods[0] = 0;
        }
    }
    public partial struct FindNearesMineJob : IJob {
        public Vector3 dronePos;
        public NativeArray<Vector3> MinesPositions;
        public NativeArray<int> occupiedIndexArray;
        private int _occupiedIndex;  
        public void Execute() {
            Vector3 nearestPos = Vector3.zero;
            float distance = float.MaxValue;
            for(int i = 0; i < MinesPositions.Length; i++) {
                if(i == 0) nearestPos = MinesPositions[i];

                 if(Vector3.Distance(dronePos, MinesPositions[i]) < distance) {
                    distance = Vector3.Distance(dronePos, MinesPositions[i]);
                    nearestPos = MinesPositions[i];
                    _occupiedIndex = i;
                 }

            }
            MinesPositions[0] = nearestPos;
            occupiedIndexArray[0] = _occupiedIndex;
        }
    }

    private void OnDestroy() {

     
        _JobHandleNearestMine = _occuiedMineIndex.Dispose(_JobHandleNearestMine);
        _jobHandle = _goodsArray.Dispose(_jobHandle);
    

    }
    public class Factory : PlaceholderFactory<float,FractionColor ,Vector3,GatheringDroneManager, GatheringDrone> { }
}

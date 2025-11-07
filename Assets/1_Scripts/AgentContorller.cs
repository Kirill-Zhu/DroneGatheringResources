using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent (typeof(LineRenderer))]
public class AgentContorller : MonoBehaviour
{
    public bool showPathWay = true; 
    [SerializeField] private Vector3 _destinationPoint;
    private NavMeshAgent _agent;
    private LineRenderer _lineRenderer;

    private void Awake() {
         _agent = GetComponent<NavMeshAgent>();
        _lineRenderer = GetComponent<LineRenderer>();
        _lineRenderer.startWidth = 0.1f;
        _lineRenderer.endWidth = 0.1f;
        _lineRenderer.positionCount = 0;
       
    }
    public void DisableNavMesh (){ 
    _agent.enabled = false;
    }
    public void EnableNavMesh() {
        _agent.enabled = true;
    }
    public void StopMove() {
        _agent.isStopped = true;
    }
   
    private void FixedUpdate() {
        if (_agent.hasPath && showPathWay)
            DrawPathway();
    }
    public void ShowPathWay(bool show) {
       
        if(show) showPathWay = show;
        else {
            _lineRenderer.positionCount = 0;
            showPathWay = false;
        }
    }
    public void SetDestinationPoint(Vector3 movePoint) {
        _agent.isStopped = false;
        _agent.destination = movePoint;
    }
    public void SetMoveSpeed(float speed) {
        _agent.speed = speed;
    }
    private void DrawPathway() {
        _lineRenderer.positionCount = _agent.path.corners.Length;
        _lineRenderer.SetPosition(0,transform.position);
        Debug.Log(_agent.path.corners.Length);
  


        Vector3 pathwayPoint = Vector3.zero;
        for (int i = 1; i < _agent.path.corners.Length; i++) {
            pathwayPoint = _agent.path.corners[i];  
            _lineRenderer.SetPosition(i, pathwayPoint);
        }
        
    }
}

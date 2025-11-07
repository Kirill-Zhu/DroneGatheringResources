using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent (typeof(AgentContorller))]
public class Unit : MonoBehaviour
{
    [SerializeField] private AgentContorller _agentContorller;
    protected delegate void State();
    protected State _state;
    [SerializeField] protected float _moveSpeed=1;
    protected Color _color;
    [SerializeField] private GameObject _graphicsPrefab;
    [SerializeField] protected List<Material> _materials;
    [SerializeField] private UnityStatusUIHandler _statusUIHandler;

    [SerializeField] private Vector3 _movePos;
    protected virtual void Awake() {
        _agentContorller = GetComponent<AgentContorller>();
        _agentContorller.DisableNavMesh();
        _agentContorller.SetMoveSpeed(_moveSpeed);

        GetGragphicsMaterials();
    }
    protected virtual void Start() {
      
    }
    private void Update() {
        _state?.Invoke();
    }

    private void GetGragphicsMaterials() {
        Renderer[] renderers = _graphicsPrefab.GetComponentsInChildren<Renderer>();
        foreach (Renderer renderer in renderers) {
            _materials.Add(renderer.material);
        }
    }
    protected void SetMaterialColor(FractionColor fractionColor) {
        switch (fractionColor) {
            case FractionColor.Blue: {
                    _color = Color.blue;
                    break;
            }
            case FractionColor.Red: {
                    _color = Color.red;
                    break;
            }
        }

        foreach (var mat in _materials) { 
            mat.color = _color;
        }
    }
    public void ShowPathWay(bool show) {
       _agentContorller.ShowPathWay(show);
    }
    protected void MoveToSapwnPos(Vector3 spawnPos) {
        transform.position = spawnPos;
        _agentContorller.EnableNavMesh();
    }

    public virtual void GoToPoint(Vector3 point) {
        SetMoveState();
        _agentContorller.SetDestinationPoint(point);
       
       
    }
    protected void StopMove() {
        _agentContorller.StopMove();
    }
    private void SetIdleState() {
        _state = null;
        _state = Idle;
        SetStateImage(0);
    }
    private void SetMoveState() {
        _state = null;
        _state = Move;
        SetStateImage(1);
    }
    protected virtual void Idle() {
        Debug.Log("Idle");
    }
    protected virtual void Move() {
        Debug.Log("Move");
    }

    public void SetMoveSpeed(float speed) { 
        _moveSpeed = speed;
        _agentContorller.SetMoveSpeed(_moveSpeed);
    }
   protected void SetStateImage(int index) {
        _statusUIHandler.SetStatus(index);
    }
}

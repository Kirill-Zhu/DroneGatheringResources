using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class UIDroneCountSlider : MonoBehaviour, IPointerUpHandler {

    [SerializeField] private GatheringDroneManager _droneManager;
    private Slider _slider;
    private void Awake() {
        _slider = GetComponent<Slider>();
    }
    public void OnPointerUp(PointerEventData eventData) {
        _droneManager.SetDronesCount(_slider.value);
        Debug.Log("Pointer Up");
    }
}

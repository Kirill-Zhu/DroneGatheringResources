using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class UnityStatusUIHandler : MonoBehaviour
{
    [SerializeField] private Image _statusImage;
    [SerializeField] private List<Sprite> _statusSprites;

    private void Awake() {
        _statusImage = GetComponent<Image>();
    }

    private void Update() {
        transform.rotation = Quaternion.LookRotation(Camera.main.transform.position - transform.position);
    }
    public void SetStatus(int spriteIndex) {
        _statusImage.sprite = _statusSprites[spriteIndex];
    }
}

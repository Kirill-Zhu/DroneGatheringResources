using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _redFractionTextMeshCounter;
    [SerializeField] private TextMeshProUGUI _blueFractionTextMeshCounter;

    private int _redFraction = 0;
    private int _blueFraction = 0;
   public void AddDrone(FractionColor color) {
        switch (color) { 
            case FractionColor.Red: {
                    _redFraction++;
                    _redFractionTextMeshCounter.text = _redFraction.ToString();
                break;
            }
            case FractionColor.Blue: {
                    _blueFraction++;
                    _blueFractionTextMeshCounter.text = _blueFraction.ToString();
                    break;
                }
        }
   }
    public void RemoveDrone(FractionColor color) {

        switch (color) {
            case FractionColor.Red: {
                    _redFraction--;
                    if (_redFraction <= 0) _redFraction = 0;
                    _redFractionTextMeshCounter.text = _redFraction.ToString();
                    break;
                }
            case FractionColor.Blue: {
                    _blueFraction--;
                    if(_blueFraction<=0) _blueFraction = 0; 

                    _blueFractionTextMeshCounter.text = _blueFraction.ToString();
                    break;
                }
        }
    }
}

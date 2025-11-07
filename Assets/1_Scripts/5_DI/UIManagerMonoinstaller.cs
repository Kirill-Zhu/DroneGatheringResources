using UnityEngine;
using Zenject;

public class UIManagerMonoinstaller : MonoInstaller
{
    [SerializeField] private UIManager _UIManager;
    public override void InstallBindings()
    {
        Container.BindInstance<UIManager>(_UIManager);
    }
}
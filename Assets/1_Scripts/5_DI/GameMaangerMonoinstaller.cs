using UnityEngine;
using Zenject;

public class GameMaangerMonoinstaller : MonoInstaller
{
    [SerializeField] private GameManager _gameManager;
    public override void InstallBindings() {
        Container.BindInstance<GameManager>(_gameManager);
    }
}
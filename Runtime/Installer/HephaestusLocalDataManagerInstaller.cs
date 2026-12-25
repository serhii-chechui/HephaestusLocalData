using HephaestusMobile.LocalData;
using UnityEngine.Scripting;
using Zenject;

[Preserve]
public class HephaestusLocalDataManagerInstaller : Installer<HephaestusLocalDataManagerInstaller>
{
    public override void InstallBindings()
    {
        Container.BindInterfacesTo<LocalDataManager>().AsSingle().NonLazy();
    }
}

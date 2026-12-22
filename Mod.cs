using Colossal.Logging;
using Game;
using Game.Modding;
using Game.SceneFlow;

namespace no_mail_hoards
{
    public class Mod : IMod
    {
        public static ILog log = LogManager.GetLogger($"{nameof(no_mail_hoards)}.{nameof(Mod)}").SetShowsErrorsInUI(false);

        public void OnLoad(UpdateSystem updateSystem)
        {
            log.Info(nameof(OnLoad));

            if (GameManager.instance.modManager.TryGetExecutableAsset(this, out var asset))
                log.Info($"Current mod asset at {asset.path}");

            // Strip mail storage from non-postal storage prefabs whenever prefabs (re)load.
            updateSystem.UpdateAt<StripMailStorageSystem>(SystemUpdatePhase.PrefabUpdate);
        }

        public void OnDispose()
        {
            log.Info(nameof(OnDispose));
        }
    }
}

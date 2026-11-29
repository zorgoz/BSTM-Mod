using System;
using HarmonyLib;
using IPA;
using IPALogger = IPA.Logging.Logger;

namespace BeatTime
{
    [Plugin(RuntimeOptions.SingleStartInit)]
    internal sealed class Plugin
    {
        private Harmony _harmony;

        internal static IPALogger Log { get; private set; }

        [Init]
        public Plugin(IPALogger logger)
        {
            Log = logger;
            _harmony = new Harmony("zorgoz.BeatTime");
            try
            {
                _harmony.PatchAll(typeof(Plugin).Assembly);
                Log.Info("BeatTime initialized.");
            }
            catch (Exception exception)
            {
                Log.Error("BeatTime could not install its Harmony patches: " + exception);
            }
        }

        [OnStart]
        public void OnStart()
        {
            Log.Info("BeatTime started.");
        }

        [OnExit]
        public void OnExit()
        {
            BeatTimeRuntime.Shutdown();
            _harmony?.UnpatchSelf();
            Log.Info("BeatTime stopped.");
        }
    }
}

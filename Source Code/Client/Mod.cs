using System;
using System.Reflection;
using System.Runtime.CompilerServices;

using Barotrauma;
using Barotrauma.LuaCs;
using HarmonyLib;
using Microsoft.Xna.Framework;

using System.IO;
using Barotrauma.Items.Components;



namespace FewerSonarMarkers
{
  public partial class Mod
  {
    public static Settings settings;

    public Harmony Harmony = new Harmony("fewer.sonar.markers");

    public void Init()
    {

      try
      {
        figureOutModVersionAndDirPath();
        createFolders();

        settings = Settings.load();
        Settings.save(settings);

        addCommands();

        patchAll();

        if (GameMain.IsMultiplayer)
        {
          GameMain.LuaCs.Networking.Receive("fsm_init", Settings.net_recieve_init);
          GameMain.LuaCs.Networking.Receive("fsm_sync", Settings.net_recieve_sync);

          Settings.askServerForSettings();
        }

        info($"{ModName} {ModVersion} Compiled");
      }
      catch (Exception e)
      {
        log("can't load Fewer Sonar Markers", Color.Orange);
        err(e);
      }
    }

    public void patchAll()
    {
      Harmony.Patch(
        original: typeof(Sonar).GetMethod("DrawSonar", AccessTools.all),
        prefix: new HarmonyMethod(typeof(Mod).GetMethod("Sonar_DrawSonar_Replace"))
      );

      Harmony.Patch(
        original: typeof(DebugConsole).GetMethod("IsCommandPermitted", AccessTools.all),
        postfix: new HarmonyMethod(typeof(Mod).GetMethod("permitCommands"))
      );
    }

    public void Dispose()
    {
      Harmony.UnpatchSelf();
      Harmony = null;
      removeCommands();
      settings = null;
    }
  }


}
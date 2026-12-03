using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;

using Barotrauma;
using Barotrauma.Networking;

using System.Text.Json;
using System.Text.Json.Serialization;
using System.Linq;
using System.Collections.Generic;

namespace FewerSonarMarkers
{
  public partial class Mod
  {
    public static Settings settings;
    public void Init()
    {
      figureOutModVersionAndDirPath();
      createFolders();
      settings = Settings.load();

      GameMain.LuaCs.Networking.Receive("fsm_init", Settings.net_recieve_init);
      GameMain.LuaCs.Networking.Receive("fsm_sync", Settings.net_recieve_sync);
    }

    public void Dispose()
    {
      settings = null;
    }
  }
}
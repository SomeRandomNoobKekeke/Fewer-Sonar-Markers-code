using System;
using Barotrauma.LuaCs;

namespace FewerSonarMarkers
{
  public partial class Mod : IAssemblyPlugin
  {
    public void Initialize() => Init();
    public void OnLoadCompleted() { }
    public void PreInitPatching() { }
  }
}
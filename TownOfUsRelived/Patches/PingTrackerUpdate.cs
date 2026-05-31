using HarmonyLib;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TownOfUs
{
    //[HarmonyPriority(Priority.VeryHigh)] // to show this message first, or be overrided if any plugins do
    [HarmonyPatch(typeof(PingTracker), nameof(PingTracker.Update))]
    public static class PingTracker_Update
    {

        [HarmonyPostfix]
        public static void Postfix(PingTracker __instance)
        {
            
            var position = __instance.GetComponent<AspectPosition>();
            position.DistanceFromEdge = new Vector3(0.5f, 1.25f, 0.0f);
            position.Alignment = AspectPosition.EdgeAlignments.LeftBottom;
            position.AdjustPosition();

            __instance.text.text =
                "<color=#0774f0>TownOfUs v" + TownOfUs.VersionString + "</color>\n" +
                $"<color=#0774f0>Ping: {AmongUsClient.Instance.Ping}ms</color>\n" +
                (!MeetingHud.Instance
                    ? 
                    "<color=#0774f0>Modded By: ScaredRabbitNL</color>\n" : "") +
                    "<color=#00FF00FF>Formerly: Donners, Term,-H,</color>\n<color=#00FF00FF>MyDragonBreath, Slushiegoose & Polus.gg</color>";
        }
    }
}

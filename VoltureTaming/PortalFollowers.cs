using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace VoltureTaming
{
    /// <summary>
    /// Tamed creatures that follow the local player and are close when the player goes through a portal arrive with
    /// the player. Works for any tamed creature (moose, voltures, wolves, boars, lox...).
    /// </summary>
    /// <remarks>
    /// The game only teleports players. When the player starts teleporting, the followers nearby are remembered by
    /// their network id. Once the player has arrived (and only if the portal was not blocked), each follower's network
    /// object is taken over and moved next to the player; the game then creates the creature there. The creature saves
    /// whom it follows, so it keeps following the player.
    /// </remarks>
    [HarmonyPatch]
    internal static class PortalFollowers
    {
        private struct Follower
        {
            public ZDOID Id;
            public Vector3 Offset;
        }

        private const float MinOffset = 1.5f;
        private const float MaxOffset = 3f;

        private static readonly List<Follower> s_followers = new List<Follower>();
        private static Vector3 s_from;

        [HarmonyPatch(typeof(Player), nameof(Player.TeleportTo))]
        [HarmonyPostfix]
        private static void TeleportStarted(Player __instance, bool __result)
        {
            if (!__result || __instance != Player.m_localPlayer)
            {
                return;
            }

            s_followers.Clear();
            if (!VoltureTamingPlugin.PortalFollowers.Value)
            {
                return;
            }

            s_from = __instance.transform.position;
            float range = VoltureTamingPlugin.PortalFollowRange.Value;
            foreach (Character character in Character.GetAllCharacters())
            {
                if (character == null || character == __instance || !character.IsTamed() || character.IsDead() ||
                    Vector3.Distance(character.transform.position, s_from) > range)
                {
                    continue;
                }

                MonsterAI ai = character.GetComponent<MonsterAI>();
                ZNetView nview = character.GetComponent<ZNetView>();
                if (ai == null || ai.GetFollowTarget() != __instance.gameObject || nview == null || !nview.IsValid())
                {
                    continue;
                }

                s_followers.Add(new Follower
                {
                    Id = nview.GetZDO().m_uid,
                    Offset = character.transform.position - s_from,
                });
            }
        }

        [HarmonyPatch(typeof(Player), "UpdateTeleport")]
        [HarmonyPostfix]
        private static void TeleportUpdated(Player __instance)
        {
            if (s_followers.Count == 0 || __instance != Player.m_localPlayer || __instance.IsTeleporting())
            {
                return;
            }

            // A blocked portal puts the player back where they started: the followers stay where they are.
            Vector3 arrival = __instance.transform.position;
            if (Vector3.Distance(arrival, s_from) > 1f)
            {
                int moved = 0;
                foreach (Follower follower in s_followers)
                {
                    if (MoveNextTo(follower, arrival))
                    {
                        moved++;
                    }
                }

                VoltureTamingPlugin.Log.LogInfo($"{moved} of {s_followers.Count} tamed followers came through the portal.");
            }

            s_followers.Clear();
        }

        private static bool MoveNextTo(Follower follower, Vector3 arrival)
        {
            ZDO zdo = ZDOMan.instance != null ? ZDOMan.instance.GetZDO(follower.Id) : null;
            if (zdo == null)
            {
                return false;
            }

            // Keep the side they were on, but close to the player and never on top of them.
            Vector3 offset = follower.Offset;
            offset.y = 0f;
            if (offset.magnitude < MinOffset)
            {
                float angle = Random.Range(0f, Mathf.PI * 2f);
                offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * MinOffset;
            }
            else if (offset.magnitude > MaxOffset)
            {
                offset = offset.normalized * MaxOffset;
            }

            Vector3 target = arrival + offset;
            target.y = ZoneSystem.instance != null && ZoneSystem.instance.FindFloor(target, out float floor)
                ? Mathf.Max(floor, arrival.y)
                : arrival.y;
            target.y += 0.5f;

            // Take the network object over so the new position is ours to send to everybody else.
            zdo.SetOwner(ZDOMan.GetSessionID());
            zdo.SetPosition(target);

            ZNetView instance = ZNetScene.instance != null ? ZNetScene.instance.FindInstance(zdo) : null;
            if (instance != null)
            {
                instance.transform.position = target;
                Rigidbody body = instance.GetComponent<Rigidbody>();
                if (body != null)
                {
                    body.linearVelocity = Vector3.zero;
                }
            }

            return true;
        }
    }
}

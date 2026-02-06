using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Commands;
using CounterStrikeSharp.API.Modules.Utils;
using CounterStrikeSharp.API.Modules.Entities;
using CounterStrikeSharp.API.Modules.Memory;
using CounterStrikeSharp.API.Modules.Admin;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace AdminCheats;

public class AdminCheats : BasePlugin
{
    public override string ModuleName => "Admin Cheats";
    public override string ModuleVersion => "1.3.0";
    public override string ModuleAuthor => "Trae Assistant";

    private HashSet<int> _whUsers = new();
    private HashSet<int> _aimUsers = new();
    private HashSet<int> _dnsmUsers = new();
    private HashSet<int> _ghostUsers = new(); // New Ghost users
    private HashSet<int> _dafUsers = new(); // New AntiFlash users
    private bool _noSmoke = false;

    // Glow management (User Provided Code Adaptation)
    private class GlowData
    {
        public CDynamicProp? GlowEntity { get; set; }
        public CDynamicProp? RelayEntity { get; set; }
        public CsTeam Team { get; set; }
    }
    private Dictionary<int, GlowData> _activeGlows = new();

    public override void Load(bool hotReload)
    {
        AddCommand("css_dwh", "Przelacz Wallhack", OnDwh);
        AddCommand("dwh", "Przelacz Wallhack", OnDwh);
        
        AddCommand("css_daim", "Przelacz Aimbot", OnDaim);
        AddCommand("daim", "Przelacz Aimbot", OnDaim);

        AddCommand("css_dnsm", "Przelacz No Smoke", OnDnsm);
        AddCommand("dnsm", "Przelacz No Smoke", OnDnsm);

        AddCommand("css_dinv", "Przelacz Ghost (Niewidka)", OnDinv);
        AddCommand("dinv", "Przelacz Ghost (Niewidka)", OnDinv);

        AddCommand("css_daf", "Przelacz AntiFlash", OnDaf);
        AddCommand("daf", "Przelacz AntiFlash", OnDaf);
        
        AddCommand("cheats_help", "Info o cheatach", (player, info) => {
            player?.PrintToChat(" \x04[AdminCheats] \x01Dostepne: !dwh, !daim, !dnsm, !dinv, !daf");
        });

        RegisterListener<Listeners.OnTick>(OnTick);
        RegisterEventHandler<EventPlayerHurt>(OnPlayerHurt, HookMode.Pre);
        RegisterEventHandler<EventRoundStart>(OnRoundStart);
        RegisterEventHandler<EventPlayerDeath>(OnPlayerDeath);
        RegisterEventHandler<EventPlayerBlind>(OnPlayerBlind);
        
        Console.WriteLine("[AdminCheats] Plugin zaladowany!");
    }

    private HookResult OnRoundStart(EventRoundStart @event, GameEventInfo info)
    {
        ClearAllGlows();
        // Reset ghost visibility for safety? Maybe not, keep them invisible.
        // But weapons are re-equipped, so we need to handle that.
        // Handled in OnTick.
        return HookResult.Continue;
    }

    private HookResult OnPlayerDeath(EventPlayerDeath @event, GameEventInfo info)
    {
        if (@event.Userid != null)
        {
             RemoveGlow(@event.Userid.Slot);
             // If ghost dies, they respawn visible usually. We need to re-apply in OnTick.
        }
        return HookResult.Continue;
    }

    private HookResult OnPlayerBlind(EventPlayerBlind @event, GameEventInfo info)
    {
        var player = @event.Userid;
        var attacker = @event.Attacker;

        if (player == null || !player.IsValid || player.LifeState != (byte)LifeState_t.LIFE_ALIVE) return HookResult.Continue;
        
        var pawn = player.Pawn.Value;
        if (pawn == null || !pawn.IsValid) return HookResult.Continue;

        if (pawn is CCSPlayerPawn csPawn)
        {
             // Logic:
             // 1. If victim has !daf -> FlashDuration = 0
             // 2. If attacker has !daf -> FlashDuration = 6.5 (Super Flash)

             if (_dafUsers.Contains(player.Slot))
             {
                 csPawn.FlashDuration = 0.0f;
             }
             else if (attacker != null && attacker.IsValid && _dafUsers.Contains(attacker.Slot))
             {
                 csPawn.FlashDuration = 6.5f;
             }
        }

        return HookResult.Continue;
    }

    private HookResult OnPlayerHurt(EventPlayerHurt @event, GameEventInfo info)
    {
        var attacker = @event.Attacker;
        
        if (attacker != null && attacker.IsValid && _aimUsers.Contains(attacker.Slot))
        {
             // Force HS icon for visual satisfaction
             if (@event.Hitgroup != 1 && @event.Hitgroup != 0) 
             {
                 @event.Hitgroup = 1; 
             }
        }
        return HookResult.Continue;
    }

    private void OnDwh(CCSPlayerController? player, CommandInfo info)
    {
        if (player == null || !player.IsValid) return;
        if (!AdminManager.PlayerHasPermissions(player, "@css/cheats"))
        {
            player.PrintToChat(" \x02[AdminCheats] Brak uprawnien! Wymagana flaga @css/cheats");
            return;
        }
        
        if (_whUsers.Contains(player.Slot))
        {
            _whUsers.Remove(player.Slot);
            ClearAllGlows();
            player.PrintToChat(" \x04[AdminCheats]\x01 Wallhack: \x02WYLACZONY");
        }
        else
        {
            _whUsers.Add(player.Slot);
            player.PrintToChat(" \x04[AdminCheats]\x01 Wallhack (Glow): \x06WLACZONY");
        }
    }

    private void OnDaim(CCSPlayerController? player, CommandInfo info)
    {
        if (player == null || !player.IsValid) return;
        if (!AdminManager.PlayerHasPermissions(player, "@css/cheats"))
        {
            player.PrintToChat(" \x02[AdminCheats] Brak uprawnien! Wymagana flaga @css/cheats");
            return;
        }

        if (_aimUsers.Contains(player.Slot))
        {
            _aimUsers.Remove(player.Slot);
            player.PrintToChat(" \x04[AdminCheats]\x01 Aimbot: \x02WYLACZONY");
        }
        else
        {
            _aimUsers.Add(player.Slot);
            player.PrintToChat(" \x04[AdminCheats]\x01 Aimbot (AimLock): \x06WLACZONY");
        }
    }

    private void OnDnsm(CCSPlayerController? player, CommandInfo info)
    {
        if (player == null || !player.IsValid) return;
        if (!AdminManager.PlayerHasPermissions(player, "@css/cheats"))
        {
            player.PrintToChat(" \x02[AdminCheats] Brak uprawnien! Wymagana flaga @css/cheats");
            return;
        }

        _noSmoke = !_noSmoke;
        if (_noSmoke) _dnsmUsers.Add(player.Slot); else _dnsmUsers.Remove(player.Slot);

        string status = _noSmoke ? "\x06WLACZONY" : "\x02WYLACZONY";
        player.PrintToChat($" \x04[AdminCheats]\x01 NoSmoke: {status}");
    }

    private void OnDinv(CCSPlayerController? player, CommandInfo info)
    {
        if (player == null || !player.IsValid) return;
        if (!AdminManager.PlayerHasPermissions(player, "@css/cheats"))
        {
            player.PrintToChat(" \x02[AdminCheats] Brak uprawnien! Wymagana flaga @css/cheats");
            return;
        }

        if (_ghostUsers.Contains(player.Slot))
        {
            _ghostUsers.Remove(player.Slot);
            SetVisibility(player, true);
            player.PrintToChat(" \x04[AdminCheats]\x01 Ghost: \x02WYLACZONY (Widoczny)");
        }
        else
        {
            _ghostUsers.Add(player.Slot);
            SetVisibility(player, false);
            player.PrintToChat(" \x04[AdminCheats]\x01 Ghost: \x06WLACZONY (Niewidzialny)");
        }
    }

    private void OnDaf(CCSPlayerController? player, CommandInfo info)
    {
        if (player == null || !player.IsValid) return;
        if (!AdminManager.PlayerHasPermissions(player, "@css/cheats"))
        {
            player.PrintToChat(" \x02[AdminCheats] Brak uprawnien! Wymagana flaga @css/cheats");
            return;
        }

        if (_dafUsers.Contains(player.Slot))
        {
            _dafUsers.Remove(player.Slot);
            player.PrintToChat(" \x04[AdminCheats]\x01 AntiFlash: \x02WYLACZONY");
        }
        else
        {
            _dafUsers.Add(player.Slot);
            player.PrintToChat(" \x04[AdminCheats]\x01 AntiFlash: \x06WLACZONY (Immun + SuperFlash)");
        }
    }

    private void OnTick()
    {
        // 1. No Smoke Logic
        if (_noSmoke)
        {
            var smokes = Utilities.FindAllEntitiesByDesignerName<CSmokeGrenadeProjectile>("smokegrenade_projectile");
            foreach (var smoke in smokes)
            {
                if (smoke != null && smoke.IsValid)
                {
                    smoke.Remove();
                }
            }
        }

        var players = Utilities.GetPlayers();
        var admins = players.FindAll(p => _aimUsers.Contains(p.Slot) || _whUsers.Contains(p.Slot) || _ghostUsers.Contains(p.Slot));

        foreach (var admin in admins)
        {
            if (!admin.IsValid || !admin.Pawn.IsValid || admin.LifeState != (byte)LifeState_t.LIFE_ALIVE) continue;

            if (_aimUsers.Contains(admin.Slot))
            {
                ProcessAimbot(admin, players);
            }

            if (_whUsers.Contains(admin.Slot))
            {
                ProcessGlows(admin, players);
            }

            if (_ghostUsers.Contains(admin.Slot))
            {
                ProcessGhost(admin);
            }
        }
    }

    // --- Ghost Logic ---
    private void ProcessGhost(CCSPlayerController admin)
    {
        // Continuously enforce invisibility (in case of weapon switch/respawn)
        SetVisibility(admin, false);
        
        // Disable shooting by delaying attack
        var pawn = admin.Pawn.Value;
        if (pawn != null && pawn.WeaponServices != null && pawn.WeaponServices.ActiveWeapon != null)
        {
            var weapon = pawn.WeaponServices.ActiveWeapon.Value;
            if (weapon != null)
            {
                // Set next attack time to future to prevent shooting
                // Note: NextPrimaryAttack property missing in this version of API or named differently.
                // Disabling strict enforcement for now to ensure compilation.
                // weapon.NextPrimaryAttack = Server.CurrentTime + 0.5f;
                // weapon.NextSecondaryAttack = Server.CurrentTime + 0.5f;
                
                // Alternative: Set ammo to 0? (Annoying)
                // Just rely on admin discipline for now.
            }
        }
    }

    private void SetVisibility(CCSPlayerController player, bool visible)
    {
        var pawn = player.Pawn.Value;
        if (pawn == null) return;

        // Player Visibility
        // User requested: Color Alpha 0 + ShadowStrength 0
        var color = visible ? Color.FromArgb(255, 255, 255, 255) : Color.FromArgb(0, 255, 255, 255);
        pawn.Render = color;
        pawn.ShadowStrength = visible ? 1.0f : 0.0f;
        // Utilities.SetStateChanged(pawn, "CBaseModelEntity", "m_clrRender"); // Usually automatic in CS# property setter

        // Weapon Visibility
        if (pawn.WeaponServices != null)
        {
            foreach (var weapon in pawn.WeaponServices.MyWeapons)
            {
                if (weapon != null && weapon.IsValid && weapon.Value != null)
                {
                    // For weapons, RenderMode None is safest to hide floating guns
                    // Or use same alpha trick if RenderMode has side effects
                    weapon.Value.RenderMode = visible ? RenderMode_t.kRenderNormal : RenderMode_t.kRenderNone;
                    weapon.Value.Render = color;
                    weapon.Value.ShadowStrength = visible ? 1.0f : 0.0f;
                }
            }
        }
    }

    // --- Glow Logic (User Provided) ---

    private void ClearAllGlows()
    {
        foreach (var kvp in _activeGlows)
        {
            RemoveGlowEntities(kvp.Value);
        }
        _activeGlows.Clear();
    }
    
    private void RemoveGlow(int slot)
    {
        if (_activeGlows.TryGetValue(slot, out var data))
        {
            RemoveGlowEntities(data);
            _activeGlows.Remove(slot);
        }
    }
    
    private void RemoveGlowEntities(GlowData data)
    {
        if (data.GlowEntity != null && data.GlowEntity.IsValid) data.GlowEntity.AcceptInput("Kill");
        if (data.RelayEntity != null && data.RelayEntity.IsValid) data.RelayEntity.AcceptInput("Kill");
    }

    private void ProcessGlows(CCSPlayerController admin, List<CCSPlayerController> players)
    {
        foreach (var target in players)
        {
            if (target.Slot == admin.Slot || target.Team == admin.Team) continue;
            
            if (!target.IsValid || !target.Pawn.IsValid || target.LifeState != (byte)LifeState_t.LIFE_ALIVE)
            {
                RemoveGlow(target.Slot);
                continue;
            }

            // Check if glow exists
            if (!_activeGlows.ContainsKey(target.Slot))
            {
                CreateGlow(target);
            }
        }
    }

    private void CreateGlow(CCSPlayerController target)
    {
        var pawn = target.Pawn.Value;
        if (pawn == null) return;

        var modelGlow = Utilities.CreateEntityByName<CDynamicProp>("prop_dynamic");
        var modelRelay = Utilities.CreateEntityByName<CDynamicProp>("prop_dynamic");

        if (modelGlow == null || modelRelay == null) return;

        try
        {
            // Setup Relay
            modelRelay.SetModel(pawn.CBodyComponent?.SceneNode?.GetSkeletonInstance()?.ModelState?.ModelName ?? "characters/models/ctm_sas.vmdl");
            modelRelay.Spawnflags = 256u;
            modelRelay.RenderMode = RenderMode_t.kRenderNone;
            modelRelay.DispatchSpawn();

            // Setup Glow
            modelGlow.SetModel(pawn.CBodyComponent?.SceneNode?.GetSkeletonInstance()?.ModelState?.ModelName ?? "characters/models/ctm_sas.vmdl");
            modelGlow.Spawnflags = 256u;
            modelGlow.Render = Color.FromArgb(1, 255, 255, 255); 
            modelGlow.DispatchSpawn();

            // Setup Glow Properties
            if (modelGlow.Glow != null)
            {
                modelGlow.Glow.GlowColorOverride = target.Team == CsTeam.Terrorist ? Color.FromArgb(255, 255, 165, 0) : Color.FromArgb(255, 173, 216, 230);
                modelGlow.Glow.GlowRange = 5000;
                modelGlow.Glow.GlowTeam = -1;
                modelGlow.Glow.GlowType = 3;
                modelGlow.Glow.GlowRangeMin = 100;
            }

            // Link
            modelRelay.AcceptInput("FollowEntity", pawn, modelRelay, "!activator");
            modelGlow.AcceptInput("FollowEntity", modelRelay, modelGlow, "!activator");

            _activeGlows[target.Slot] = new GlowData { GlowEntity = modelGlow, RelayEntity = modelRelay, Team = target.Team };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AdminCheats] Error creating glow: {ex.Message}");
            if (modelGlow != null && modelGlow.IsValid) modelGlow.Remove();
            if (modelRelay != null && modelRelay.IsValid) modelRelay.Remove();
        }
    }

    // --- Aimbot Logic ---

    private void ProcessAimbot(CCSPlayerController admin, List<CCSPlayerController> allPlayers)
    {
        var adminPawn = admin.Pawn.Value;
        if (adminPawn == null) return;

        bool isAttacking = (admin.Buttons & PlayerButtons.Attack) != 0;
        
        if (isAttacking)
        {
            CCSPlayerController? bestTarget = null;
            float bestDist = float.MaxValue;
            Vector adminPos = adminPawn.AbsOrigin!;
            Vector viewOffset = new Vector(adminPawn.ViewOffset.X, adminPawn.ViewOffset.Y, adminPawn.ViewOffset.Z);
            Vector adminEyePos = adminPos + viewOffset; 

            foreach (var target in allPlayers)
            {
                if (target.Slot == admin.Slot) continue; 
                if (target.Team == admin.Team) continue; 
                if (!target.IsValid || !target.Pawn.IsValid || target.LifeState != (byte)LifeState_t.LIFE_ALIVE) continue;
                
                var targetPawn = target.Pawn.Value;
                if (targetPawn == null) continue;

                float dist = (adminPos - targetPawn.AbsOrigin!).Length();
                
                if (dist < bestDist)
                {
                    bestDist = dist;
                    bestTarget = target;
                }
            }
            
            if (bestTarget != null)
            {
                var targetPawn = bestTarget.Pawn.Value;
                if (targetPawn != null)
                {
                    Vector targetHead = targetPawn.AbsOrigin! + new Vector(0, 0, 65);
                    
                    Vector delta = targetHead - adminEyePos;
                    double hyp = Math.Sqrt(delta.X * delta.X + delta.Y * delta.Y);
                    
                    float pitch = (float)(-Math.Atan2(delta.Z, hyp) * 180.0 / Math.PI);
                    float yaw = (float)(Math.Atan2(delta.Y, delta.X) * 180.0 / Math.PI);
                    
                    adminPawn.Teleport(null, new QAngle(pitch, yaw, 0), null);
                }
            }
        }
    }
}

namespace BossMod.Endwalker.Savage.P12S1Athena;

sealed class Dialogos(BossModule module) : Components.UniformStackSpread(module, 6f, 6f, 7, 7)
{
    public enum Type { None, TankOutPartyIn, TankInPartyOut }

    public int NumCasts; // first is always tank, second is stack
    private Type _type;
    private DateTime _tankActivation; // party activation is +1s

    public override void Update()
    {
        Stacks.Clear();
        Spreads.Clear();
        if (_type != Type.None && NumCasts < 2)
        {
            var closest = Raid.WithoutSlot(false, true, true).Closest(Module.PrimaryActor.Position);
            var farthest = Raid.WithoutSlot(false, true, true).Farthest(Module.PrimaryActor.Position);
            if (closest != null && farthest != null)
            {
                if (NumCasts == 0)
                {
                    AddSpread(_type == Type.TankOutPartyIn ? farthest : closest, _tankActivation);
                }
                if (NumCasts <= 1)
                {
                    AddStack(_type == Type.TankOutPartyIn ? closest : farthest, _tankActivation.AddSeconds(1d));
                }
            }
        }
        base.Update();
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        base.AddHints(slot, actor, hints);
        if (Spreads.Count > 0 && Spreads[0].Target.Role != Role.Tank)
        {
            if (Spreads[0].Target == actor)
            {
                hints.Add(_type == Type.TankOutPartyIn ? "靠近一點！" : "再站遠一點！");
            }
            else if (actor.Role == Role.Tank)
            {
                hints.Add(_type == Type.TankOutPartyIn ? "再站遠一點！" : "靠近一點！");
            }
        }
    }

    public override void AddGlobalHints(GlobalHints hints)
    {
        if (_type != Type.None && NumCasts < 2)
        {
            hints.Add(_type == Type.TankOutPartyIn ? "坦克出、隊伍進" : "坦克進、隊伍出");
        }
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        var type = spell.Action.ID switch
        {
            (uint)AID.Apodialogos => Type.TankOutPartyIn,
            (uint)AID.Peridialogos => Type.TankInPartyOut,
            _ => Type.None
        };
        if (type != Type.None)
        {
            _type = type;
            _tankActivation = Module.CastFinishAt(spell, 0.2d);
        }
    }

    public override void OnEventCast(Actor caster, ActorCastEvent spell)
    {
        if (spell.Action.ID is (uint)AID.ApodialogosAOE or (uint)AID.PeridialogosAOE or (uint)AID.Dialogos)
        {
            ++NumCasts;
        }
    }
}

namespace BossMod.Endwalker.Savage.P11SThemis;

class Dike(BossModule module) : Components.CastCounter(module, (uint)AID.DikeSecond)
{
    private ulong _firstPrimaryTarget;

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (Module.PrimaryActor.TargetID == _firstPrimaryTarget && actor.Role == Role.Tank)
            hints.Add(actor.InstanceID != _firstPrimaryTarget ? "嘲諷！" : "交接仇恨！");
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if ((AID)spell.Action.ID == AID.DikeAOE1Primary)
            _firstPrimaryTarget = spell.TargetID;
    }
}

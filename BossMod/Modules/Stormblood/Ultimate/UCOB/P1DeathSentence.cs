namespace BossMod.Stormblood.Ultimate.UCOB;

// TODO: generalize to tankswap
class P1DeathSentence(BossModule module) : BossComponent(module)
{
    private Actor? _caster;
    private ulong _targetId;

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        if (_caster == null || _caster.TargetID != _targetId)
            return;

        if (actor.InstanceID == _targetId)
            hints.Add("交接仇恨！");
        else if (actor.Role == Role.Tank)
            hints.Add("嘲諷！");
    }

    public override void OnCastStarted(Actor caster, ActorCastInfo spell)
    {
        if (spell.Action.ID == (uint)AID.DeathSentence)
        {
            _caster = caster;
            _targetId = spell.TargetID;
        }
    }
}

namespace BossMod.RealmReborn.Trial.T09WhorleaterH;

class Hints(BossModule module) : BossComponent(module)
{
    public override void AddGlobalHints(GlobalHints hints)
    {
        var converters = Module.Enemies((uint)OID.Converter);
        var converter = converters.Count != 0 ? converters[0] : null;
        if (converter != null && converter.IsTargetable)
            hints.Add($"啟動 {converter.Name}，否則會滅團！");

        var wavetooth = Module.Enemies((uint)OID.WavetoothSahagin);
        var countW = wavetooth.Count;
        for (var i = 0; i < countW; ++i)
        {
            var w = wavetooth[i];
            if (w.IsTargetable && !w.IsDead)
            {
                hints.Add("打掉魚人，否則會失去控制！");
                break;
            }
        }

        var spumes = Module.Enemies((uint)OID.Spume);
        var countS = spumes.Count;
        for (var i = 0; i < countS; ++i)
        {
            var s = spumes[i];
            if (s.IsTargetable && !s.IsDead)
            {
                hints.Add("打掉泡沫！");
                return;
            }
        }
    }

    public override void AddHints(int slot, Actor actor, TextHints hints)
    {
        var tails = Module.Enemies((uint)OID.Tail);
        var tail = tails.Count != 0 ? tails[0] : null;
        // SID 2124 = Bluemage Tank Mimikry
        if (tail != null && tail.FindStatus((uint)SID.Invincibility) == null && tail.FindStatus((uint)SID.MantleOfTheWhorl) != null)
        {
            if ((actor.Class.GetClassCategory() is ClassCategory.Caster or ClassCategory.Healer || actor.Class is Class.BLU && actor.FindStatus(2124u) == null) && actor.TargetID == tail.InstanceID)
                hints.Add("打頭！（打尾巴會把傷害反彈到你身上）");
            else if (actor.Class.GetClassCategory() is ClassCategory.PhysRanged && actor.TargetID == Module.PrimaryActor.InstanceID)
                hints.Add("打尾巴！（打頭會把傷害反彈到你身上）");
        }
    }

    public override void DrawArenaForeground(int pcSlot, Actor pc)
    {
        var converters = Module.Enemies((uint)OID.Converter);
        var converter = converters.Count != 0 ? converters[0] : null;
        if (converter != null && converter.IsTargetable)
            Arena.AddCircle(converter.Position, 1.4f, Colors.Safe);
    }
}

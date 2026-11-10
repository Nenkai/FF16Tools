namespace FF16Tools.Files.Timelines.Elements.General;

public class EnableDestructorCollision : TimelineElementBase, ITimelineRangeElement
{
    public EnableDestructorCollision()
    {
        UnionType = TimelineElementType.EnableDestructorCollision;
    }

    public string? Name { get; set; }
    public int Field_0x04 { get; set; }

    public override void Read(SmartBinaryStream bs)
    {
        long basePos = bs.Position;
        ReadMeta(bs);

        Name = bs.ReadStringPointer(basePos);
        Field_0x04 = bs.ReadInt32();
    }

    public override void Write(SmartBinaryStream bs)
    {
        long baseMetaPos = bs.Position;
        WriteMeta(bs);

        bs.AddStringPointer(Name, relativeBaseOffset: baseMetaPos);
        bs.WriteInt32(Field_0x04);
    }

    public override uint GetSize() => GetMetaSize() + 0x08;
}

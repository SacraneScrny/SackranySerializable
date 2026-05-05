using System.Collections.Generic;

namespace SackranySerializable.Storage
{
    internal class SlotIndex
    {
        public Dictionary<int, SaveSlotMeta> Slots { get; set; } = new();
    }
}

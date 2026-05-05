namespace SackranySerializable.Serialization
{
    internal interface ISerialize
    {
        object Get();
        void Set(object value);
    }
}

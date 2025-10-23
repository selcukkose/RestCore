using ProtoBuf;

namespace Obiwan.Clients.Core.Services.Constants;

[ProtoContract]
public class OfflineStorage
{
    [ProtoMember(1)] public List<KeyValuePair> KeyValuePairs { get; set; }
}

[ProtoContract]
public class KeyValuePair
{
    [ProtoMember(1)] public string Key { get; set; }

    [ProtoMember(2)] public string Value { get; set; }
    
    [ProtoMember(3)] public TimeSpan ExpireAt { get; set; }
}
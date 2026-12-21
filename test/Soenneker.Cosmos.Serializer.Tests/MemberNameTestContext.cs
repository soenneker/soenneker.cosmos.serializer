using System.Text.Json.Serialization;

namespace Soenneker.Cosmos.Serializer.Tests;

[JsonSerializable(typeof(string))]
internal sealed partial class MemberNameTestContext : JsonSerializerContext
{
}

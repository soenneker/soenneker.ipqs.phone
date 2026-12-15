using System.Text.Json;
using System.Text.Json.Serialization;
using Soenneker.Ipqs.Phone.Dtos;

namespace Soenneker.Ipqs.Phone;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, GenerationMode = JsonSourceGenerationMode.Metadata,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, ReadCommentHandling = JsonCommentHandling.Skip, UseStringEnumConverter = true)]
[JsonSerializable(typeof(PhoneDetailsDto))]
internal partial class IpqsPhoneJsonContext : JsonSerializerContext
{
}

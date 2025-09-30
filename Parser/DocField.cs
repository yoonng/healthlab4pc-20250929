using System.Text.Json.Serialization;

using System;
using System.Text.Json.Serialization; // JsonPropertyNameAttribute
// using System.Collections.Generic; // 필요하면 추가

public sealed class DocField : IEquatable<DocField>
{
    [JsonPropertyName("name")]
    public string name { get; }

    [JsonPropertyName("type")]
    public string type { get; }

    [JsonPropertyName("value")]
    public float value { get; }

    [JsonPropertyName("range")]
    public string range { get; }

    [JsonPropertyName("realValue")]
    public float? realValue { get; }

    public DocField(string name, string type, float value, string range, float? realValue)
    {
        this.name = name;
        this.type = type;
        this.value = value;
        this.range = range;
        this.realValue = realValue;
    }

    public override bool Equals(object obj)
    {
        return Equals(obj as DocField);
    }

    public bool Equals(DocField other)
    {
        if (other == null) return false;
        return string.Equals(name, other.name, StringComparison.Ordinal) &&
               string.Equals(type, other.type, StringComparison.Ordinal) &&
               value.Equals(other.value) &&
               string.Equals(range, other.range, StringComparison.Ordinal) &&
               Nullable.Equals(realValue, other.realValue);
    }

    public override int GetHashCode()
    {
        int hash = 17;
        hash = hash * 23 + (name != null ? name.GetHashCode() : 0);
        hash = hash * 23 + (type != null ? type.GetHashCode() : 0);
        hash = hash * 23 + value.GetHashCode();
        hash = hash * 23 + (range != null ? range.GetHashCode() : 0);
        hash = hash * 23 + (realValue.HasValue ? realValue.Value.GetHashCode() : 0);
        return hash;
    }

    public override string ToString()
    {
        return $"DocField {{ Name = {name}, Type = {type}, Value = {value}, Range = {range}, RealValue = {realValue} }}";
    }

    // 'with' 키워드 대신 일부 값만 바꿔서 새 객체 만드는 메서드
    public DocField With(string name = null, string type = null, float? value = null, string range = null, float? realValue = null)
    {
        return new DocField(
            name ?? this.name,
            type ?? this.type,
            value ?? this.value,
            range ?? this.range,
            realValue ?? this.realValue
        );
    }
}

using System.Text.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization; // JsonPropertyNameAttribute 사용하려면 필요

public sealed class Doc : IEquatable<Doc>
{
    [JsonPropertyName("title")]
    public string title { get; }

    [JsonPropertyName("fields")]
    public IReadOnlyList<DocField> fields { get; }

    public Doc(string title, IReadOnlyList<DocField> fields)
    {
        this.title = title;
        this.fields = fields;
    }

    public override bool Equals(object obj)
    {
        return Equals(obj as Doc);
    }

    public bool Equals(Doc other)
    {
        if (other == null) return false;
        if (!string.Equals(title, other.title, StringComparison.Ordinal)) return false;

        if (fields == null && other.fields == null) return true;
        if (fields == null || other.fields == null) return false;
        if (fields.Count != other.fields.Count) return false;

        for (int i = 0; i < fields.Count; i++)
        {
            if (!EqualityComparer<DocField>.Default.Equals(fields[i], other.fields[i]))
                return false;
        }

        return true;
    }

    public override int GetHashCode()
    {
        int hash = 17;
        hash = hash * 23 + (title != null ? title.GetHashCode() : 0);
        if (fields != null)
        {
            foreach (var f in fields)
            {
                hash = hash * 23 + (f != null ? f.GetHashCode() : 0);
            }
        }
        return hash;
    }

    public override string ToString()
    {
        return $"Doc {{ Title = {title}, Fields.Count = {(fields != null ? fields.Count.ToString() : "null")} }}";
    }

    // C# 7.3에는 'with'가 없으므로 비슷한 기능의 복사 메서드를 만들어줌
    public Doc With(string title = null, IReadOnlyList<DocField> fields = null)
    {
        return new Doc(title ?? this.title, fields ?? this.fields);
    }
}

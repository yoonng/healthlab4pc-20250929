using System;
using System.Collections.Generic;
using TheHealthLab4PC;

public sealed class Result : IEquatable<Result>
{
    public ResultInfo Info { get; }
    public IReadOnlyDictionary<ResultType, Doc> Docs { get; }

    public Result(ResultInfo info, IReadOnlyDictionary<ResultType, Doc> docs)
    {
        Info = info;
        Docs = docs;
    }

    // 값 기반 Equals
    public override bool Equals(object obj)
    {
        return Equals(obj as Result);
    }

    public bool Equals(Result other)
    {
        if (other == null) return false;
        if (!EqualityComparer<ResultInfo>.Default.Equals(Info, other.Info)) return false;

        // Dictionary 값 비교 (참조 비교가 아니라 내용 비교가 필요하면 커스터마이징)
        if (Docs == null && other.Docs == null) return true;
        if (Docs == null || other.Docs == null) return false;
        if (Docs.Count != other.Docs.Count) return false;

        foreach (var kvp in Docs)
        {
            Doc otherDoc;
            if (!other.Docs.TryGetValue(kvp.Key, out otherDoc)) return false;
            if (!EqualityComparer<Doc>.Default.Equals(kvp.Value, otherDoc)) return false;
        }

        return true;
    }

    public override int GetHashCode()
    {
        int hash = 17;
        hash = hash * 23 + (Info != null ? Info.GetHashCode() : 0);
        if (Docs != null)
        {
            foreach (var kvp in Docs)
            {
                hash = hash * 23 + kvp.Key.GetHashCode();
                hash = hash * 23 + (kvp.Value != null ? kvp.Value.GetHashCode() : 0);
            }
        }
        return hash;
    }

    public override string ToString()
    {
        return $"Result {{ Info = {Info}, Docs.Count = {(Docs != null ? Docs.Count.ToString() : "null")} }}";
    }

    // C# 7.3에는 'with' 키워드가 없으므로 복사 메서드를 직접 구현
    public Result With(ResultInfo info = null, IReadOnlyDictionary<ResultType, Doc> docs = null)
    {
        return new Result(info ?? this.Info, docs ?? this.Docs);
    }
}


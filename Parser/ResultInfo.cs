using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

[Serializable]
public class ResultInfo
{
    [JsonPropertyName("sum")]
    public ResultSum sum { get; }

    [JsonPropertyName("danger_field")]
    public List<string> dangerFields { get; }

    [JsonPropertyName("score")]
    public float score { get; set; }

    internal void AddSum(string name, int value)
    {
        switch (value)
        {
            case 1:
                this.sum.danger++;
                this.dangerFields.Add(name);
                break;
            case 2:
                this.sum.warn++;
                break;
            case 3:
                this.sum.attention++;
                break;
            case 4:
                this.sum.normal++;
                break;
            case 5:
                this.sum.attention++;
                break;
            case 6:
                this.sum.warn++;
                break;
            case 7:
                this.sum.danger++;
                this.dangerFields.Add(name);
                break;
            default:
                throw new NotImplementedException();
        }
    }

    public ResultInfo()
    {
        this.sum = new ResultSum();
        this.dangerFields = new List<string>();
        this.score = 0f;
    }
}

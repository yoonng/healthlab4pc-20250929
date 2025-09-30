using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;


public partial class ResultParser
{
    private const int CODEPAGE = 949;

    private static readonly Regex TitlePattern = ParserRegexHelper.DocTitleRegex();
    private static readonly Regex IntPattern = ParserRegexHelper.IntRegex();
    private static readonly Regex FloatPattern = ParserRegexHelper.FloatRegex();
    
    private readonly string zipPath;
    private readonly Encoding korean;

    public ResultParser(string zipPath)
    {
        this.zipPath = zipPath;
        
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        this.korean = Encoding.GetEncoding(CODEPAGE);
    }

    public async Task<Result> Parse()
    {
        FileStream zipStream = File.OpenRead(zipPath);
        var archive = new ZipArchive(zipStream, ZipArchiveMode.Read, false, this.korean);

        var parser = new HtmlParser();
        var info = new ResultInfo();
        var map = new Dictionary<ResultType, Doc>();

        foreach (var entry in archive.Entries)
        {
            if (!entry.Name.EndsWith("htm")) continue;

            StreamReader html = new StreamReader(entry.Open());
            var htmlDoc = await parser.ParseDocumentAsync(await html.ReadToEndAsync());

            if (!int.TryParse(entry.Name.Substring(0, 2), out var typeInt))
                continue;

            var resultType = (ResultType)typeInt;
            var doc = resultType == ResultType.BodyComposition
                ? this.ParseBodyCompositionDoc(htmlDoc, info)
                : ParseDoc(htmlDoc, info);
            
            if (doc.fields.Count <= 0) continue;
            map.Add(resultType, doc);
        }

        return new Result(info, map);
    }
    public Result ParseSync()
    {
        FileStream zipStream = File.OpenRead(zipPath);
        var archive = new ZipArchive(zipStream, ZipArchiveMode.Read, false, this.korean);

        var parser = new HtmlParser();
        var info = new ResultInfo();
        var map = new Dictionary<ResultType, Doc>();

        foreach (var entry in archive.Entries)
        {
            if (!entry.Name.EndsWith("htm")) continue;

            StreamReader html = new StreamReader(entry.Open(), korean);
            var htmlDoc = parser.ParseDocument(html.ReadToEnd());

            if (!int.TryParse(entry.Name.Substring(0, 2), out var typeInt))
                continue;

            var resultType = (ResultType)typeInt;
            var doc = resultType == ResultType.BodyComposition
                ? this.ParseBodyCompositionDoc(htmlDoc, info)
                : ParseDoc(htmlDoc, info);

            if (doc.fields.Count <= 0) continue;
            map.Add(resultType, doc);
        }

        return new Result(info, map);
    }

    private Doc ParseBodyCompositionDoc(IParentNode htmlDoc, ResultInfo info)
    {
        var title = TitlePattern.Match(htmlDoc
                .QuerySelector("body > table:nth-child(1) > tbody > tr:nth-child(1) > td").TextContent)
            .Groups[1].Value
            .Trim();

        var scoreText = htmlDoc.QuerySelector("body > table:nth-child(67) > tbody > tr > td > strong").TextContent;
        info.score = float.Parse(FloatPattern.Match(scoreText).Groups[1].Value);
        
        var fields = new List<DocField>
        {
            MakeField(
                "체지방함량",
                "Kg",
                "body > table:nth-child(31) > tbody > tr > td:nth-child(2)"),
            MakeField(
                "체지방백분율",
                "%",
                "body > table:nth-child(38) > tbody > tr > td:nth-child(2)"),
            MakeField(
                "복부지방비율",
                string.Empty,
                "body > table:nth-child(45) > tbody > tr > td:nth-child(2)"),
            MakeField(
                "비만수준(ODB)",
                "%",
                "body > table:nth-child(50) > tbody > tr:nth-child(2) > td:nth-child(2)"),
            MakeField(
                "신체품질매개변수(BMI)",
                "Kg/M2",
                "body > table:nth-child(50) > tbody > tr:nth-child(3) > td:nth-child(2)"),
            MakeField(
                "기초 대사(BMR)",
                "kcal",
                "body > table:nth-child(50) > tbody > tr:nth-child(4) > td:nth-child(2)"),
        };

        return new Doc(title, fields);

        float GetValue(string selector, string unit)
        {
            var elem = htmlDoc.QuerySelector(selector);
            var text = string.IsNullOrWhiteSpace(unit)
                ? elem.TextContent
                : elem.TextContent.Replace(unit, string.Empty);
            return float.Parse(text.Trim());
        }

        DocField MakeField(string name, string type, string selector)
        {
            var value = GetValue(selector, type);
            return new DocField(
                name,
                type,
                value,
                null,
                null);
        }
    }

    private static Doc ParseDoc(IParentNode htmlDoc, ResultInfo info)
    {
        var title = TitlePattern.Match(htmlDoc
            .QuerySelector("body > table:nth-child(1) > tbody > tr:nth-child(1) > td > font").TextContent)
            .Groups[1].Value;
        var fields = new List<DocField>();
            
        var rows = htmlDoc.QuerySelectorAll(".table > tbody > tr:not(:first-child)");
                
        foreach (var row in rows)
        {
            var name = row.QuerySelector("td:first-child").TextContent;
            var levelImg = row.QuerySelector("td:last-child > img")?.GetAttribute("src");
            if (string.IsNullOrWhiteSpace(levelImg) || !levelImg.Contains("YC")) continue;

            var value = int.Parse(IntPattern.Match(levelImg).Groups[1].Value);

            var range = row.QuerySelector("td:nth-child(2)")?.TextContent;
            var realValueStr = row.QuerySelector("td:nth-child(3)")?.TextContent;
            float? realValue = null;

            if (!string.IsNullOrWhiteSpace(realValueStr))
            {
                realValue = float.Parse(FloatPattern.Match(realValueStr).Groups[1].Value);
            }
            fields.Add(ParseIntField(name, value, range, realValue, info));
        }

        return new Doc(title, fields);
    }

    private static DocField ParseIntField(string name, int level, string range, float? realValue, ResultInfo info)
    {
        var type = "7";
        if (7 < level)
        {
            switch (level)
            {
                case 8:
                    level = 2;
                    info.sum.normal++;
                    break;
                case 9:
                    level = 1;
                    info.sum.warn++;
                    break;
                case 10:
                    level = 3;
                    info.sum.warn++;
                    break;
                default:
                    throw new NotImplementedException();
            }

            type = "3";
        }
        else
        {
            info.AddSum(name, level);
        }
        
        return new DocField(name, type, level, range, realValue);
    }

    public static class ParserRegexHelper
    {
        // readonly로 미리 생성 → 재사용 가능 → 성능상 이득
        private static readonly Regex _docTitleRegex =
            new Regex(@"\((.*?)\)", RegexOptions.Compiled);

        private static readonly Regex _intRegex =
            new Regex(@"([0-9]+)", RegexOptions.Compiled);

        private static readonly Regex _floatRegex =
            new Regex(@"([0-9.]+)", RegexOptions.Compiled);

        public static Regex DocTitleRegex()
        {
            return _docTitleRegex;
        }

        public static Regex IntRegex()
        {
            return _intRegex;
        }

        public static Regex FloatRegex()
        {
            return _floatRegex;
        }
    }
}

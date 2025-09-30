using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace TheHealthLab4PC.Parser
{
    public class ResultData
    {
        [JsonProperty("id")]
        public string id { get; set; }

        /// <summary>
        /// 센터ID
        /// </summary>
        [JsonProperty("cid")]
        public string cid { get; set; }

        [JsonProperty("info")]
        public ResultInfo info { get; set; }

        [JsonProperty("docs")]
        public IReadOnlyDictionary<string, Doc> docs { get; set; }

        public ResultData()
        {
            // 기본값 초기화 (C# 7.3에는 init/set default! 사용 불가)
            id = string.Empty;
            cid = string.Empty;
            info = null;
            docs = null;
        }

        public HttpContent ToForm()
        {
            // Newtonsoft.Json 기반 직렬화
            var json = JsonConvert.SerializeObject(this);
            return new StringContent(json, Encoding.UTF8, "application/json");
        }

        public string ToJSON()
        {
            // Newtonsoft.Json 기반 직렬화
            var json = JsonConvert.SerializeObject(this);
            return json;
        }
    }
}

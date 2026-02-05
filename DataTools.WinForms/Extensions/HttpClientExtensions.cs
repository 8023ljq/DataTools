using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Web;

namespace DataTools.WinForms.Extensions
{
    /// <summary>
    /// HttpClient 异步请求扩展
    /// </summary>
    public static class HttpClientExtensions
    {
        private static readonly HttpClient _httpClient;

        static HttpClientExtensions()
        {
            // 配置 Handler 忽略 SSL 证书错误
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };

            _httpClient = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
            
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "DataTools-WinForms-Agent");
        }

        /// <summary>
        /// 无参 GET 请求
        /// </summary>
        public static async Task<T?> GetAsync<T>(string url)
        {
            return await _httpClient.GetFromJsonAsync<T>(url);
        }

        /// <summary>
        /// 带参 GET 请求
        /// </summary>
        public static async Task<T?> GetAsync<T>(string url, Dictionary<string, string> parameters)
        {
            var uriBuilder = new UriBuilder(url);
            var query = HttpUtility.ParseQueryString(uriBuilder.Query);
            foreach (var param in parameters)
            {
                query[param.Key] = param.Value;
            }
            uriBuilder.Query = query.ToString();
            return await GetAsync<T>(uriBuilder.ToString());
        }

        /// <summary>
        /// POST 请求 (JSON)
        /// </summary>
        public static async Task<T?> PostAsync<T>(string url, object data)
        {
            var response = await _httpClient.PostAsJsonAsync(url, data);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();
        }

        /// <summary>
        /// 直接下载字符串 (用于处理不规则 JSON 或本地路径模拟)
        /// </summary>
        public static async Task<string> GetStringAsync(string url)
        {
            return await _httpClient.GetStringAsync(url);
        }
    }
}

using System;
using Core.Utility;
using RazorEngine;
using RazorEngine.Configuration;
using RazorEngine.Templating;

namespace Core.Extensions
{
    public static class TemplateHelper
    {
        public static string RunCompile(this string template, object data)
        {
            new TemplateServiceConfiguration { CachingProvider = new DefaultCachingProvider() };
            return Engine.Razor.RunCompile(template, Singleton<Random>.Inst.Next(99999).ToString(), null, data);
        }
    }
}

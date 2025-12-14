using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Core.Utility.Spiders
{
    public class VirtualWebBrowser
    {
        private class ActionEvent
        {
            public Action<WebBrowser> Action { set; get; }
            public Func<WebBrowser, bool> ConditionEnd { set; get; }
            public Func<WebBrowser, bool> ConditionContinue { set; get; }
        }

        private readonly List<ActionEvent> steps = new List<ActionEvent>();
        public void AddStep(Action<WebBrowser> action, Func<WebBrowser, bool> conditionEnd = null, Func<WebBrowser, bool> conditionContinue = null)
        {
            steps.Add(new ActionEvent { Action = action, ConditionEnd = conditionEnd, ConditionContinue = conditionContinue });
        }

        private static bool isRunning = false;

        public async Task<bool> Run()
        {
            if (steps.Count == 0) return false;

            var tcsThread = new TaskCompletionSource<bool>();
            Thread th = null;
            
            th = new Thread(() =>
            {
                while(isRunning)
                {                    
                    Task.Delay(100).Wait();
                }
                isRunning = true;
                var stepIndex = 0;

                using (var web = new WebBrowser())
                {
                    web.ScriptErrorsSuppressed = true;
                    web.AllowNavigation = true;
                    web.Disposed += (s, e) => Application.ExitThread();
                    web.DocumentCompleted += (s, e) =>
                    {
                        // Kiểm tra nếu mất mạng thì cũng cho kết thúc luôn
                        if (web.DocumentTitle == "Navigation Canceled" || web.DocumentTitle == "This page can’t be displayed")
                        {
                            Application.ExitThread();
                            tcsThread.TrySetResult(false);
                            return;
                        }
                        // Kiểm tra nếu mất mạng thì cũng cho kết thúc luôn

                        var end = steps[stepIndex].ConditionEnd;
                        var @continue = steps[stepIndex].ConditionContinue;

                        if (end == null && @continue == null)
                        {
                            Application.ExitThread();
                            tcsThread.TrySetResult(true);
                            return;
                        }

                        if (end(web)) // Nếu web lấy đc không thỏa mãn nội dung lấy được. Mà trang
                        {
                            if (@continue == null || !@continue(web)) // Mà trang có thể bị reload thì có thể sẽ cho load tiếp
                            {
                                Application.ExitThread();
                                tcsThread.TrySetResult(true);
                            }
                            return;
                        }

                        stepIndex++;

                        if (stepIndex <= steps.Count - 1)
                        {
                            steps[stepIndex].Action(web);
                            return;
                        }

                        Application.ExitThread();
                        tcsThread.TrySetResult(true);
                    };

                    steps[stepIndex].Action(web);
                    Application.Run();
                }
            });
            th.SetApartmentState(ApartmentState.STA);
            th.Start();
            var taskDelay = Task.Delay(60000);

            var taskDone = await Task.WhenAny(tcsThread.Task, taskDelay);
            isRunning = false;
            if(taskDone != tcsThread.Task)
            {
                th.Abort();
                tcsThread.TrySetResult(false);
                return false;
            }
            return true;
        }
    }

    public static class WebBrowserExt
    {
        public static HtmlElement FindByAttribute(this WebBrowser webBrowser, string tagName, string attrName, string attrValue)
        {
            var aElements = webBrowser.Document.GetElementsByTagName(tagName).Cast<HtmlElement>();
            return aElements.FirstOrDefault(c => c.GetAttribute(attrName) == attrValue);
        }
        public static HtmlElement FindAByHref(this WebBrowser webBrowser, string href) => webBrowser.FindByAttribute("a", "href", href);
    }
}

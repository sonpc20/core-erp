/// <reference path="../Plugins/linq/linq.js" />
/*

post(methodServer, data, done)
+ Ajax Post
- methodServer: Phương thức ở server cần được gọi
- data: dữ liệu cần truyền đi ví dụ: {name: "Nguyễn Văn A", age: 20}
- done: phương thức xử lý sau khi thực hiện request thành công
- options 


get(methodServer, data, done)
+ Ajax Get: giống Ajax Post, phương thức thực hiện là GET

doPostTimer(methodServer, data, timeInterval, process, waiting, endWhen)
+ Thực hiện một phương thức ajax mà lặp đi lặp lại theo một chu kỳ
- methodServer: Phương thức ở server cần được gọi
- data: dữ liệu cần gửi đi từ client
- timeInterval: chu kỳ cần lặp
- process: phương thức xử lý sau khi thực hiện request thành công
- waiting: phương thức để gợi ý là có thực hiện đợi một chờ một vấn đề gì đó khi thực hiện chu kỳ tiếp theo hay không
- endWhen: phương thức đưa ra điều kiện khi nào thì sẽ dừng, không lặp lại nữa

clearThreadGet(methodServer)
clearThreadPOST(methodServer)
+ Clear thread thực hiện methodServer

*/

/* Class để thực hiện các function ajax */
// methodAjax, methodServer, data, timeInterval, lastRequest, process, waiting, endWhen, onerror
function CoreAjax(typeAction_)
{
    // Đây là Assembly chứa đối tượng có phương thức ajax
    this.assembly = "Core.Sites.Apps"; // Mặc định
    // Type của đối tượng chứa phương thức ajax trong Assembly
    this.typeAction = typeAction_;

    this.createRequestUrl = function(method)
    {
        if (this.assembly == null || this.assembly == "") this.assembly = "Core.Sites.Apps";
        return "/Services/Ajax.aspx?_n=" + this.assembly + "&_o=" + encodeURIComponent(this.typeAction) + "&_m=" + method;
    }

    var DownloadResult = function()
    {
        this.request = null; this.popup = null; this.doing = false;
        var timeout = null;
        this.start = () =>
        {
            this.doing = true;
            timeout = setTimeout(() => { this.popup = CoreAlert("Đang thực hiện tải tệp", null, () => { this.abort(); }); }, 1000);
            
        }
        this.abort = function()
        {
            if (this.request != null && this.doing) { this.request.abort(); this.end(); };
        }
        this.end = function()
        {
            if (timeout != null) { clearTimeout(timeout); timeout = null; }
            if (this.popup != null) { this.doing = false; this.popup.hide(); }
        }
    }

    // thực hiện method download file
    this.download = function(method, data, done, error)
    {
        return this.downloadHelper(this.createRequestUrl(method), { data: data, httpMethod: "POST", done: done, error: error });
    }
    this.downloadHelper = function (url, op)
    {
        var result = new DownloadResult();
        result.start();
        var option = {            
            successCallback: function (url)
            {
                if (op.done != null) op.done(url);
                result.end();
            },
            failCallback: function (r)
            {
                if (arguments[0] != "")
                {
                    eval("var res = " + arguments[0]);
                    if (op.error != null) op.error(res);
                    else Core.alertError(res.Data.MessageError);
                }
                result.end();
            }
        };
        $.extend(option, op == null ? {} : op);
        result.request = $.fileDownload(url, option);

        return result;
    }

    // Timer để check việc hiển thị thông báo trong quá trình gọi ajax
    this.timer          = null;
    this.currentOverlay = null;
    this.templateOverlay = "<div class='overlay-loading'></div>";    
    this.userOverlay     = true;
    this.alertWhenFail   = true;
    this.msgNotConnected = "Không thể kết nối tới Server. Vui lòng thử lại";

    this.post = function (methodServer, options) { options.methodServer = methodServer; options.methodAjax = "POST"; return this.doAjax(options); };
    this.post2 = function (methodServer, options)
    {
        // Xử lý data truyền vào
        var dataPost = typeof options.data === "function" ? options.data() : options.data;
        if (dataPost == null) dataPost = {};

        var newData = {};
        Enumerable.From(dataPost).ForEach(function (item) { newData[item.Key] = JSON.stringify(item.Value); });
        dataPost = newData;
        options.contentType = "application/json";

        this.post(methodServer, options);
    }

    // Thực hiện một request ajax
    this.doAjax = function (options) // methodAjax, methodServer, data, done, error, options
    {        
        options.dataType = "json";
        options.urlRequest = this.createRequestUrl(options.methodServer);
        return this.doAjaxHelper(options)
    }
    this.doAjaxHelper = function (options)
    {
        this.hideSpinner();

        // Xử lý data truyền vào
        var dataPost = typeof options.data === "function" ? options.data() : options.data;
        if (dataPost == null) dataPost = {};

        CoreAjax.format(dataPost);
        dataPost.sessionId = App.sessionId;

        if (options.contentType == null) options.contentType = "application/x-www-form-urlencoded";

        // Cấu hình fetch
        var fetchOptions =
        {
            method: options.methodAjax || 'POST',
            headers: { 'Content-Type': options.contentType || 'application/json' },
            body: options.contentType === 'application/x-www-form-urlencoded' ? new URLSearchParams(dataPost).toString() : JSON.stringify(dataPost) };

        // Nếu dùng GET thì bỏ body
        if (fetchOptions.method.toUpperCase() === 'GET') delete fetchOptions.body;

        const controller    = new AbortController();
        const signal        = controller.signal;
        fetchOptions.signal = signal; 

        var request = fetch(options.urlRequest, fetchOptions)
            .then(response => { return response.json(); })
            .then(res =>
            {
                try
                {
                    if (res.Data != null)
                    {
                        if (res.Data.SiteMaintenance != null) { App.maintenance(res); return; }

                        if (res.Data.ErrorType === "EndException" || res.Data.ErrorTypeInner === "EndException");
                        else if (res.Data.ErrorType === "NotAuthenException" || res.Data.ErrorTypeInner === "NotAuthenException")
                        {
                            App.login();
                            return;
                        }
                        else if (res.Data.MessageError != null)
                        {
                            Core.notifyError(res.Data.MessageError);
                            if (options.error) options.error(res);
                            return;
                        }

                        if (res.JavaScript) eval(res.JavaScript);
                        
                    }

                    if (options.done) options.done(res);
                }
                finally
                {
                    this.hideSpinner();
                }
            })
            .catch(error =>
            {
                this.hideSpinner();
                // if (options.error) options.error(error);
                if (options.fail) options.fail(error);

                if (this.alertWhenFail && error.name !== "AbortError")
                {
                    // Core.notify(...); có thể bổ sung nếu cần
                }
            });

        // Hiển thị overlay nếu cần
        if (options.blockOverlay) return request;
        if (this.userOverlay || options.userOverlay === true) this.showSpinner();
        return controller;
    };
    this.showSpinner = function (byTarget)
    {
        timer = setTimeout(() =>
        {
            if (byTarget == null) byTarget = document.body;
            target = byTarget;
            if (target.jquery != null) target = target[0];
            if (!target.querySelector('.e-spinner')) ej.popups.createSpinner({ target: target });
            ej.popups.showSpinner(target);
        }, 500);
    }
    this.hideSpinner = function ()
    {
        if (timer != null) clearTimeout(timer);
        if (target == null) return;
        ej.popups.hideSpinner(target);
    }

    var timer  = null;
    var target = null;

    this.doPostTimer = function (options) { options.methodAjax = "POST"; this.clearThread(options.methodAjax, options.methodServer); this.doTimer(options); };
    this.doGetTimer  = function (options) { options.methodAjax = "GET";  this.clearThread(options.methodAjax, options.methodServer); this.doTimer(options); };

    this.doTimer = function (options) { this.threadDoAjax(options); }

    this.doPostTimeout = function (options) { options.methodAjax = "POST"; this.doTimeout(options); }
    this.doGetTimeout  = function (options) { options.methodAjax = "GET"; this.doTimeout(options); }
    this.doTimeout     = function (options)
    {
        this.clearThread(options.methodAjax, options.methodServer);
        options.endWhen = () => true;
        options.waiting = null;
        this.doTimer(options);
    };

    // Lưu trữ các timer thread đang chạy
    this.threadTimer     = {};
    this.threadTimerAjax = {};

    // Thực hiện xử lý cụ thể trong doTimer
    // endWhen: Khi phương thức trả về false thì kết thúc thread luôn
    this.threadDoAjax = function (options) // methodAjax, methodServer, data, process, lastRequest, timeInterval, waiting, endWhen, onerror
    {
        // nếu có sự kiện thực hiện đợi chờ một việc gì đó thì dừng lại chờ
        if (options.waiting != null && options.waiting()) 
        {
            // request lại cho đến khi thoát khỏi waiting
            this.smoothingThread(options);
            return;
        }

        // Thực hiện ajax
        this.threadTimerAjax[options.methodAjax + "_" + options.methodServer] = this.doAjax(options.methodAjax, options.methodServer, options.data, res =>
        {
            // Nếu có sử lý sau khi gọi phương thức ajax thì gọi process
            if (options.process != null) options.process(res);

            // nếu như có function để kiểm tra việc kết thúc thread thì gọi đến nó
            if (options.endWhen != null && options.endWhen(res)) { this.clearThread(options.methodAjax, options.methodServer); return; };

            // làm mượt chu kỳ thread
            this.smoothingThread(options);
        },
        res =>
        {
            if (options.error != null) options.error(res);

            // Có lỗi vẫn tiếp tục chạy cho đến khi kết thúc
            // nếu như có function để kiểm tra việc kết thúc thread thì gọi đến nó
            if (options.endWhen != null && options.endWhen(res)) { this.clearThread(options.methodAjax, options.methodServer); return; };

            // làm mượt chu kỳ thread
            this.smoothingThread(options);
        });
    }
    // phương thức làm mượt thread
    this.smoothingThread = function (options) // lastRequest, methodAjax, methodServer, data, timeInterval, process, waiting, endWhen, onerror
    {
        // clear lại timeout trước đó đi
        this.clearThread(options.methodAjax, options.methodServer);

        // Tính toán lại thời gian thực hiện request
        // Đảm bảo cứ sau timeInterval sẽ thực hiện một lần
        var ti = options.lastRequest == null ? options.timeInterval : options.timeInterval - (new Date() - options.lastRequest);

        // Nếu mà thời gian thực hiện trước đó mà lớn hơn cả chu kỳ thì lấy lại là 20s
        ti = ti <= 0 ? options.timeInterval : ti;

        // thiết lập lại ngày giờ lần cuối cùng thực hiện request
        options.lastRequest = new Date();

        // setTimeout để chạy chu trình tiếp theo
        this.threadTimer[options.methodAjax + "_" + options.methodServer] = setTimeout(() => { this.doTimer(options); }, ti);
    }
    
    this.getTimerGetOf   = function (methodServer) { return this.threadTimer["GET_" + methodServer];  };
    this.getTimerPostOf  = function (methodServer) { return this.threadTimer["POST_" + methodServer]; };
    this.clearThreadGet  = function (methodServer) {        this.clearThread("GET", methodServer);    };
    this.clearThreadPOST = function (methodServer) {        this.clearThread("POST", methodServer);   };

    // clear timer of thread 
    this.clearThread = function (methodAjax, methodServer)
    {
        var request = this.threadTimerAjax[methodAjax + "_" + methodServer];
        if (request != null)
        {
            request.abort();
            this.threadTimerAjax[methodAjax + "_" + methodServer] = null;
        }

        // Lấy ra timer của phương thức ajax đang gọi
        var thisTimer = this.threadTimer[methodAjax + "_" + methodServer];
        if (thisTimer != null) 
        {            
            clearTimeout(thisTimer);
            this.threadTimer[methodAjax + "_" + methodServer] = null;
        }
    }
}

CoreAjax.format = function (dataPost)
{    
    if (dataPost.path == null) dataPost.path = window.location.pathname + window.location.search;
}

CoreAjax.buildType = function (typeAction)
{
    var result = {}

    var ta = typeAction.split(',');
    if (ta.length > 0) result.type = ta[0];
    if (ta.length > 1) result.assembly = ta[1];
    if (result.assembly == null || result.assembly == "") result.assembly = "Core.Sites.Apps";
    result.type = encodeURIComponent(result.type);
    
    return result;
}

function cachedScript(url, options = {})
{
    const isLocalhost = location.hostname === 'localhost' || location.hostname === '127.0.0.1';
    const cache       = isLocalhost ? false : (options.cache !== undefined ? options.cache : true);
    const finalUrl    = cache ? url : url + (url.includes('?') ? '&' : '?') + '_=' + Date.now();

    return fetch(finalUrl, { cache: cache ? 'default' : 'no-store' }).then(response =>
    {
        if (!response.ok) throw new Error(`Failed to load script: ${url}`);
        return response.text();
    })
    .then(scriptText =>
    {
        // Eval script ngay sau khi tải xong
        (0, eval)(scriptText); // đảm bảo eval global scope

        // Gọi callback nếu có
        if (typeof options.success === 'function') options.success();

        return scriptText; // trả về nội dung script nếu cần
    })
    .catch(err =>
    {
        if (typeof options.error === 'function') options.error(err);
        throw err; // để gọi .catch() phía sau nữa được
    });
}

function cachedCSS(url, options = {})
{
    const cache = options.cache !== undefined ? options.cache : true;
    const finalUrl = cache ? url : url + (url.includes('?') ? '&' : '?') + '_=' + Date.now();

    return new Promise((resolve, reject) =>
    {
        // Kiểm tra nếu đã được load để tránh trùng lặp
        if (document.querySelector(`link[href="${finalUrl}"]`))
        {
            if (typeof options.success === 'function') options.success();
            return resolve();
        }

        const link = document.createElement('link');
        link.rel = 'stylesheet';
        link.href = finalUrl;

        link.onload = () =>
        {
            if (typeof options.success === 'function') options.success();
            resolve();
        };

        link.onerror = (err) =>
        {
            if (typeof options.error === 'function') options.error(err);
            reject(new Error(`Failed to load CSS: ${url}`));
        };

        document.head.appendChild(link);
    });
}
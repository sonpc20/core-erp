using Core.Business.Entities;
using Core.Settings;
using System.Collections.Generic;

namespace Core.Sites.Libraries.Business
{
    public partial class WebCenter
    {
        public partial class SettingVariables
        {
            public int Run_CreateNewLabel_Time { get; set; }
        }

        public partial class Worker
        {
            public partial class One
            {
                public class CreateNewLabel : WorkerControl
                {
                    protected override int Time => Worker.Center.Setting.Run_CreateNewLabel_Time;

                    protected override void Work()
                    {
                        List<Language> languages = null;
                        void getLanguages() => languages = Language.Inst.GetAllToList();

                        while (!Worker.Center.LabelNewQueue.IsEmpty)
                        {
                            if(Worker.Center.LabelNewQueue.TryDequeue(out Label.QueueItem item))
                            {
                                var label = Label.GetByLexicon(1, item.Lexicon);
                                // Nếu chưa có Label thì tạo Label theo cả hai ngôn ngữ
                                if (label == null)
                                {
                                    if (languages == null) getLanguages();

                                    label = new Label
                                    {
                                        CompanyId   = BackendSetting.CompanyFullPermission,
                                        CreatedDate = Stw.DateNow,
                                        Description = item.Value,
                                        Lexicon     = item.Lexicon,
                                        ForJs       = item.ForJs,
                                        IsSystem    = true
                                    };
                                    label.Insert();

                                    foreach(var language in languages)
                                    {
                                        var labelLanguage = new LabelLanguage
                                        {
                                            LabelId    = label.LabelId,
                                            LanguageId = language.LanguageId,
                                            Value      = item.Value
                                        };
                                        labelLanguage.Insert();
                                    }
                                }

                                // Nếu đã có Label rồi. Mà Label mới lại cần cho Js thì sẽ thực hiện Update khi ForJs = false
                                else if (item.ForJs && !label.ForJs) Label.UpdateForJs(label.LabelId, true);
                            }
                        }
                    }
                }
            }
        }
    }
}
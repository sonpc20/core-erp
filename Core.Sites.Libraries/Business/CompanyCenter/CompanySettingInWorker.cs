using Core.Business.Entities;
using System.Collections.Generic;

namespace Core.Sites.Libraries.Business.CompanyCenter
{
    public class CompanySettingInWorker : CompanySetting
    {
        private List<ReloadHelper> Reloads { get; set; } = new List<ReloadHelper> { };

        public void Start()
        {

        }
        public void Reload() => Reloads.ForEach(reload => { if (reload.If()) reload.Do(); });
        private void AddReload<TReload>() where TReload : ReloadHelper, new()
        {
            var reload = new TReload { Cs = this };
            Reloads.Add(reload);
            reload.Do();
        }
        
        abstract class ReloadHelper
        {
            public CompanySettingInWorker Cs { set; get; }

            public abstract bool If();
            public abstract void Do();
        }
    }
}
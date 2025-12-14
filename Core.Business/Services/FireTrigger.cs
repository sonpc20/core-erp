using Core.Business.Entities.Workers;
using Core.Business.Entities;
using Core.DataBase.ADOProvider;
using System;
using System.Collections.Generic;

namespace Core.Business.Services
{
    public class FireTrigger
    {
        public enum TriggerType : byte
        {
            Unknown = 0,
            Insert  = 1,
            Delete  = 2,
            Update  = 3
        }

        public class Barrel<TContext, TTrigger> where TContext : Context<TTrigger> where TTrigger : Trigger<TTrigger>, new()
        {
            public List<ProcessBase<TContext, TTrigger>> Processes { private set; get; } = new List<ProcessBase<TContext, TTrigger>> { };

            public void Add<TProcess>() where TProcess : ProcessBase<TContext, TTrigger>, new() => Processes.Add(new TProcess());
        }

        public abstract class Context<TTrigger> : IDisposable where TTrigger : Trigger<TTrigger>, new()
        {
            public void Init() => OnInit();
            protected virtual void OnInit() { }

            public IDataBaseService Service  { set; get; }
            public CompanySetting   Setting  { set; get; }
            public TTrigger         ET       { set; get; }

            public abstract bool    Done_Old {      get; }
            public abstract bool    Done_New {      get; }

            public TriggerType TriggerType => ET.TriggerType;

            public void Dispose() => GC.SuppressFinalize(this);

            public virtual void PrepareWhenUpdate() { }
        }

        public abstract class ProcessBase<TContext, TTrigger> where TContext : Context<TTrigger> where TTrigger : Trigger<TTrigger>, new()
        {
            public virtual bool CanRun(TContext context) => true;
            public void Work(TContext context, IDataBaseService service)
            {
                switch (context.TriggerType)
                {
                    case TriggerType.Insert:                              WhenInsert(context, service); break;
                    case TriggerType.Update: context.PrepareWhenUpdate(); WhenUpdate(context, service); break;
                    case TriggerType.Delete:                              WhenDelete(context, service); break;
                }
            }

            protected abstract void WhenInsert(TContext context, IDataBaseService service);
            protected abstract void WhenDelete(TContext context, IDataBaseService service);
            protected abstract void WhenUpdate(TContext context, IDataBaseService service);

            public virtual void DeleteData(int companyId, IDataBaseService service) { }
        }
        public abstract class Process<TContext, TTrigger> : ProcessBase<TContext, TTrigger> where TContext : Context<TTrigger> where TTrigger : Trigger<TTrigger>, new()
        {
            protected abstract int Key_Old(TContext context);
            protected abstract int Key_New(TContext context);
            protected abstract bool WhenNotChangeEntity(TContext context);
            protected abstract bool DataChanged(TContext context);

            protected bool IsDone_Old(TContext context) => context.Done_Old && Done_Old(context);
            protected bool IsDone_New(TContext context) => context.Done_New && Done_New(context);

            protected virtual bool Done_Old(TContext context) => true;
            protected virtual bool Done_New(TContext context) => true;

            protected abstract void Delete(TContext context, IDataBaseService service);
            protected abstract void Insert(TContext context, IDataBaseService service);
            protected abstract void Update(TContext context, IDataBaseService service);

            protected sealed override void WhenDelete(TContext context, IDataBaseService service)
            {
                if (!IsDone_Old(context)) return;     // Chứng từ xóa mà chưa chốt thì không phải tính gì
                if (Key_Old(context) == 0) return; // Chứng từ bị xóa mà không thuộc Entity nào thì không phải tính

                Delete(context, service);
            }
            protected sealed override void WhenInsert(TContext context, IDataBaseService service)
            {
                if (!IsDone_New(context))  return;     // Chứng từ thêm mới mà chưa chốt thì không phải tính gì
                if (Key_New(context) == 0) return; // Chứng từ thêm mới mà không thuộc Entity nào thì không phải tính

                Insert(context, service);
            }
            protected sealed override void WhenUpdate(TContext context, IDataBaseService service)
            {
                // Nếu sửa chứng từ đã được duyệt thành chưa duyệt
                // Mà chứng từ trước đó có Entity => Loại bỏ số lưu cũ đi
                if (IsDone_Old(context) && !IsDone_New(context))
                {
                    if (Key_Old(context) > 0) Delete(context, service);
                }

                // Nếu sửa chứng từ mà lúc trước chưa duyệt, và giờ đổi trạng thái sang đã duyệt
                else if (!IsDone_Old(context) && IsDone_New(context))
                {
                    if (Key_New(context) > 0) Insert(context, service);
                }

                // Nếu như sửa chứng đã được duyệt và trạng thái chứng từ sau khi sửa cũng là duyệt
                else if (IsDone_Old(context) && IsDone_New(context))
                {
                    // Thì nếu không chỉnh sửa Entity 
                    // Thì update lại phần chênh lệch sinh ra
                    if (Key_Old(context) == Key_New(context))
                    {
                        if (Key_New(context) > 0)
                        {
                            if (WhenNotChangeEntity(context))
                            {
                                if (DataChanged(context))
                                    Update(context, service);
                            }
                            else
                            {
                                Delete(context, service);
                                Insert(context, service);
                            }
                        }
                    }

                    // Ngược lại. Nếu là thay đổi nhóm Entity
                    // Thì xóa số liệu Entity cũ đi đẩy sang cho Entity mới
                    else
                    {
                        if (Key_Old(context) > 0) Delete(context, service);
                        if (Key_New(context) > 0) Insert(context, service);
                    }
                }
            }
        }
    }
}
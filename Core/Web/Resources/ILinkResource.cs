using System;
namespace Core.Web.Resources
{
    public interface ILinkResource
    {
        string Path { get; }
        string Site { get; }
        string Content { get; }
        SourceFor SourceFor { get; }
    }

    public enum SourceFor : byte
    {
        All = 0,
        MobileOnly = 1,
        DesktopOnly = 2
    }
}
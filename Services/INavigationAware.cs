using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Brainrot.Services
{
    public interface INavigationAware
    {
        void OnNavigatedBack();
    }
}

namespace Brainrot.Services
{
    public interface ISidebarActionsProvider
    {
        IReadOnlyList<SidebarAction> GetSidebarActions();
    }
}


namespace Brainrot.Services
{
    public enum SidebarActionKind
    {
        Normal,
        Primary,
        Accent,
        Danger
    }

    public class SidebarAction
    {
        public string Text { get; set; }
        public bool Enabled { get; set; } = true;
        public SidebarActionKind Kind { get; set; } = SidebarActionKind.Normal;
        public Action Invoke { get; set; }
        public SidebarAction()
        {

        }

        public SidebarAction(string text, Action invoke)
        {
            Text = text;
            Invoke = invoke;
        }

        public SidebarAction(string text, Action invoke, SidebarActionKind kind)
        {
            Text = text;
            Invoke = invoke;
            Kind = kind;
        }
    }
}

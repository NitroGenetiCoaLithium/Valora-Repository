using System;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public abstract class NavigationActionBase
    {
        private readonly Form _currentForm;

        protected NavigationActionBase(Form currentForm)
        {
            _currentForm = currentForm ?? throw new ArgumentNullException(nameof(currentForm));
        }

        protected Form CurrentForm => _currentForm;

        public abstract void Execute();
    }

    public sealed class ReturnToHomeNavigation : NavigationActionBase
    {
        public ReturnToHomeNavigation(Form currentForm) : base(currentForm)
        {
        }

        public override void Execute()
        {
            Form3 homeForm = (Form3.CurrentHomeForm != null && !Form3.CurrentHomeForm.IsDisposed)
                ? Form3.CurrentHomeForm
                : new Form3();

            homeForm.Show();
            homeForm.BringToFront();
            CurrentForm.Close();
        }
    }
}
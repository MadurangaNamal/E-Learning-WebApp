namespace ELearning.Presentation.Layout;

public partial class SideNavBar
{
    private bool _isCollaped = false;

    private void ToggleSidebar()
    {
        _isCollaped = !_isCollaped;
    }
}

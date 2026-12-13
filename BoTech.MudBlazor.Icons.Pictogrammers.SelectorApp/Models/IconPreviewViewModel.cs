using MudBlazor;

namespace BoTech.MudBlazor.Icons.Pictogrammers.SelectorApp.Models
{
    public class IconPreviewViewModel
    {
        public string IconName { get; private set; }
        public string IconPath { get; private set; }

        public Color SelectedPreviewIconColor
        {
            get => field;
            set
            {
                field = value;
                UpdateCodeTemplate();
            }
        }
        public Size SelectedPreviewIconSize
        {
            get => field;
            set
            {
                field = value;
                UpdateCodeTemplate();
            }
        } = Size.Large;
        public string CodeTemplate { get; set; }

        public IconPreviewViewModel(string iconName, string iconPath)
        {
            IconName = iconName;
            IconPath = iconPath;
            UpdateCodeTemplate();
        }

        private void UpdateCodeTemplate()
        {
            CodeTemplate = $"<MudIcon Icon=\"PictogrammerIcons.{IconName}\"\n"
                           + $"    Color=\"{SelectedPreviewIconColor.ToString()}\"\n"
                           + $"    Size=\"{SelectedPreviewIconSize.ToString()}\"/>";
        }
    }
}

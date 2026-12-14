using BoTech.MudBlazor.Icons.Pictogrammers.SelectorApp.Models;
using Microsoft.AspNetCore.Components;
using MudBlazor;
using System.Reflection;

namespace BoTech.MudBlazor.Icons.Pictogrammers.SelectorApp.Pages
{
    public partial class Home
    {
        [Inject]
        protected IJsApiService JsApiService { get; set; } = null!;

        /// <summary>
        /// Internal const to set a max of icon entries.
        /// </summary>
        private int _pageSize = 30;
        /// <summary>
        /// The current page the user selected.
        /// </summary>
        public int CurrentPage
        {
            get => _currentPage;
            set
            {
                _currentPage = value;
                ShowSelectedIconsPage();
            }
        }
        private int _currentPage = 1;
        private int _pageCount = 0;
        /// <summary>
        /// Current search text.
        /// </summary>
        private string SearchText
        {
            get;
            set => SearchForIconsAndShow(value);
        }
        /// <summary>
        /// Contains all icons which are displayed on the current selected page.
        /// Key => Name
        /// Value => svg
        /// </summary>
        private Dictionary<string, string> VisibleIcons { get; set; } = new Dictionary<string, string>();
        /// <summary>
        /// Contains all icons from the search results or all icons that are available.
        /// Key => Name
        /// Value => svg
        /// </summary>
        private Dictionary<string, string> _iconsToShow = new Dictionary<string, string>();
        /// <summary>
        /// All available icons within the package.
        /// Key => Name
        /// Value => svg
        /// </summary>
        private Dictionary<string, string> _availableIcons = new Dictionary<string, string>();
        /// <summary>
        /// Current icon that the user selected.
        /// </summary>
        public IconPreviewViewModel SelectedIcon { get; set; }
        /// <summary>
        /// Loads all icons on startup
        /// </summary>
        /// <returns></returns>
        protected override Task OnInitializedAsync()
        {
            LoadAllSvgStrings();
            ShowSelectedIconsPage();
            return base.OnInitializedAsync();
        }
        /// <summary>
        /// Searches for icons that contains the search text (Ignore case comparison)
        /// </summary>
        /// <param name="searchText">The search text that the user enters.</param>
        private void SearchForIconsAndShow(string searchText)
        {
            searchText = searchText.ToLower();
            _iconsToShow = _availableIcons.Where(icon => icon.Key.ToLower().Contains(searchText))
                .ToDictionary();
            _currentPage = 0;
            ShowSelectedIconsPage();
        }
        /// <summary>
        /// Switches from the last selected page to a new page.
        /// The current page is defined in <see cref="CurrentPage"/>
        /// </summary>
        private void ShowSelectedIconsPage()
        {
            VisibleIcons = _iconsToShow
                .Skip((_currentPage - 1) * _pageSize)
                .Take(_pageSize)
                .ToDictionary(x => x.Key, x => x.Value);
            _pageCount = _iconsToShow.Count / _pageSize;
        }
        /// <summary>
        /// Loads all svgs and names using reflection from <see cref="PictogrammerIcons"/>
        /// </summary>
        private void LoadAllSvgStrings()
        {
            List<FieldInfo> svgCodeProperties = typeof(PictogrammerIcons)
                .GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)
                .Where(f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
                .ToList();
            foreach (FieldInfo svgCodeProperty in svgCodeProperties)
            {
                _availableIcons.Add(svgCodeProperty.Name, (string)svgCodeProperty.GetRawConstantValue());
            }
            _iconsToShow = _availableIcons;
            SelectedIcon = new IconPreviewViewModel(_availableIcons.First().Key, _availableIcons.First().Value);
        }
        /// <summary>
        /// Will be called when the user presses on a icon which is displayed in the grid.
        /// </summary>
        private void OnIconClick(KeyValuePair<string, string> icon)
        {
            SelectedIcon = new IconPreviewViewModel(icon.Key, icon.Value);
        }
        private async Task CopyTextToClipboard() => await JsApiService.CopyToClipboardAsync(SelectedIcon.CodeTemplate);
    }
}

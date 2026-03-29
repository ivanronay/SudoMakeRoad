using Sudo_Make_Road.ViewModel.TextureHandling;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.ForViews
{
    internal class GenerationSettingsViewModel : ViewModelBase
    {
        public int MapSize { get; private set; }
        public int StartingMoney { get; private set; }
        #region Radio buttons is selected properties

        private bool _isSmallSelected;
        public bool IsSmallSelected
        {
            get => _isSmallSelected;
            set
            {
                _isSmallSelected = value;
                OnPropertyChanged();
                if (value == true)
                {
                    MapSize = 50;
                }
            }
        }
        private bool _isMediumSelected;
        public bool IsMediumSelected
        {
            get => _isMediumSelected;
            set
            {
                _isMediumSelected = value;
                OnPropertyChanged();
                if (value == true)
                {
                    MapSize = 100;
                }
            }
        }
        private bool _isLargeSelected;
        public bool IsLargeSelected
        {
            get => _isLargeSelected;
            set
            {
                _isLargeSelected = value;
                OnPropertyChanged();
                if (value == true)
                {
                    MapSize = 150;
                }
            }
        }

        private bool _isStandardSelected;
        public bool IsStandardSelected
        {
            get => _isStandardSelected;
            set
            {
                _isStandardSelected = value;
                OnPropertyChanged();
                if (value == true)
                {
                    StartingMoney = 400; //MEG KELL BESZÉLNI
                }
            }
        }
        private bool _isSandboxSelected;
        public bool IsSandboxSelected
        {
            get => _isSandboxSelected;
            set
            {
                _isSandboxSelected = value;
                OnPropertyChanged();
                if (value == true)
                {
                    StartingMoney = int.MaxValue;
                }
            }
        }
        #endregion


        private Dictionary<string, BitmapImage> _textureCache;
        public BitmapImage LogoTexture => _textureCache["Logo"];
        public BitmapImage BackgroundTexture => _textureCache["Background"];
        public BitmapImage GenerateButtonTexture => _textureCache["Generate"];


        public GenerationSettingsViewModel()
        {
            IsMediumSelected = true;
            IsStandardSelected = true;
            _textureCache = new Dictionary<string, BitmapImage>
            {
                {"Logo", ImageLoader.Load("Assets/Images/StartMenu/Logo.png") },
                {"Background", ImageLoader.Load("Assets/Images/StartMenu/LogoBackground_Field_Wheat.png") },
                {"Generate", ImageLoader.Load("Assets/Images/StartMenu/Generate_btn.png") },
            };
        }
    }
}

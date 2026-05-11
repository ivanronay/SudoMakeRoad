using Sudo_Make_Road.ViewModel.TextureHandling;
using System.Windows.Media.Imaging;

namespace Sudo_Make_Road.ViewModel.ViewModels
{
    internal class GenerationSettingsViewModel : ViewModelBase
    {
        public int MapSize { get; private set; }
        private int _startingMoney;
        public int StartingMoney
        {
            get => _startingMoney;
            private set { _startingMoney = value; OnPropertyChanged(); }
        }
        #region Radio buttons is selected properties

        private bool _isSmallSelected;
        public bool IsSmallSelected
        {
            get => _isSmallSelected;
            set
            {
                _isSmallSelected = value;
                OnPropertyChanged();
                if (value)
                {
                    _isLargeSelected = false;
                    _isMediumSelected = false;
                    MapSize = 50;
                    UpdateStartingMoney();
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
                if (value)
                {
                    _isLargeSelected = false;
                    _isSmallSelected = false;
                    MapSize = 100;
                    UpdateStartingMoney();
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
                if (value)
                {
                    _isSmallSelected = false;
                    _isMediumSelected = false;
                    MapSize = 1000;
                    UpdateStartingMoney();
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
                if (value)
                {
                    _isSandboxSelected = false;
                    UpdateStartingMoney();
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
                if (value)
                {
                    IsStandardSelected = false;
                    UpdateStartingMoney();
                }
            }
        }

        private void UpdateStartingMoney()
        {
            if (IsSandboxSelected)
            {
                StartingMoney = 999999;
            }
            else if (IsStandardSelected)
            {
                if (IsSmallSelected) StartingMoney = 2500;
                else if (IsMediumSelected) StartingMoney = 5000;
                else if (IsLargeSelected) StartingMoney = 10000;
            }
        }
        #endregion


        private Dictionary<string, BitmapImage?> _textureCache;
        public BitmapImage? LogoTexture => _textureCache["Logo"];
        public BitmapImage? BackgroundTexture => _textureCache["Background"];
        public BitmapImage? GenerateButtonTexture => _textureCache["Generate"];


        public GenerationSettingsViewModel()
        {
            _textureCache = new Dictionary<string, BitmapImage?>
            {
                {"Logo", ImageLoader.Load("Assets/Images/StartMenu/Logo.png") },
                {"Background", ImageLoader.Load("Assets/Images/StartMenu/LogoBackground_Field_Wheat.png") },
                {"Generate", ImageLoader.Load("Assets/Images/StartMenu/Generate_btn.png") },
            };
            IsMediumSelected = true;
            IsStandardSelected = true;
        }
    }
}

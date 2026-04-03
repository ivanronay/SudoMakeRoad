using Sudo_Make_Road.ViewModel.Core;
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
                if (value == true && _isSmallSelected)
                {
                    StartingMoney = 400; //MEG KELL BESZÉLNI
                }
                else if (value == true && _isMediumSelected)
                {
                    StartingMoney = 800; //MEG KELL BESZÉLNI
                }
                if (value == true && _isLargeSelected)
                {
                    StartingMoney = 1500; //MEG KELL BESZÉLNI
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
                {"Logo", ImageLoader.Load("Images/Logo.png") },
                {"Background", ImageLoader.Load("Images/LogoBackground_Field_Wheat.png") },
                {"Generate", ImageLoader.Load("Images/Generate_btn.png") },
            };
        }
    }
}

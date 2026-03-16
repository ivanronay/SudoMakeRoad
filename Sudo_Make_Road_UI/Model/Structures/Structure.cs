using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road.Model.Structures
{
    public abstract class Structure
    {
        public Vector<int> Position { get; private set; }
        public abstract string TextureKey { get; }
        public Structure(Vector<int> position) // could be protected?
        {
            Position = position;
        }
    }

    public abstract class StaticStructure : Structure
    {
        public StaticStructure(Vector<int> position) : base(position) { } // could be protected?
    }

    public abstract class InteractiveStructure : Structure
    {
        public InteractiveStructure(Vector<int> position) : base(position) { }

        public abstract void Interact();
    }

    public abstract class IndustrialBuilding : InteractiveStructure
    {
        protected Dictionary<GoodsType, int> _storage = new Dictionary<GoodsType, int>();
        protected int _productionRate;

        protected IndustrialBuilding(Vector<int> position, int productionRate) : base(position)
        {
            _productionRate = productionRate;
        }

        public abstract void Produce();

        public override void Interact()
        {
            throw new NotImplementedException();
        }
    }
}

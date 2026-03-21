using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Types.Interfaces;

namespace Sudo_Make_Road.Model.Structures
{
    public abstract class Structure : IStaticObject
    {
        public Vector<int> Position { get; protected set; }

        protected Structure(Vector<int> position)
        {
            Position = position;
        }

        protected Structure() : this(default) { }
    }

    public abstract class StaticStructure : Structure
    {
        public StaticStructure(Vector<int> position) : base(position) { } // could be protected?
        public StaticStructure() : base(default) { }
    }

    public abstract class InteractiveStructure : Structure, IInteractive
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

        protected IndustrialBuilding() : base(default) { }

        public abstract void Produce();

        public override void Interact()
        {
            throw new NotImplementedException();
        }
    }
}

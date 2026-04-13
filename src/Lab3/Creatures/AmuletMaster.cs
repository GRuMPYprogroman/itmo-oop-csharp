using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.VO;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public class AmuletMaster : AbstractCreature
{
    public AmuletMaster() : base(new Attack(5), new Health(2)) { }
}
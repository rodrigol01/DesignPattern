using DesignPattern.Behavioral.Mediator.Mediator;

namespace DesignPattern.Behavioral.Mediator.Colleagues;

public abstract class ModuleBase(IMediator mediator) : IMediatorColleague
{
    protected IMediator? Mediator;

    public void SetMediator(IMediator mediator)
        => Mediator = mediator;
}
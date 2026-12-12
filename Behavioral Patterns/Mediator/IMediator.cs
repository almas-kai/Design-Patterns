namespace Mediator;

///<summary>
///  The contract between the components and the mediator. A component only reports that something happened to it.
///</summary>
internal interface IMediator
{
    void Notify(Component sender);
}

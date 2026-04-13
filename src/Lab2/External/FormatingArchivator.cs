namespace Itmo.ObjectOrientedProgramming.Lab2.External;

public class FormatingArchivator : Archivator
{
    private readonly Formatter _formatter;

    public FormatingArchivator(Formatter formatter)
    {
        _formatter = formatter;
    }

    public override void Archive(Message message)
    {
        _formatter.WriteHeader(message);
        _formatter.WriteBody(message);
    }
}
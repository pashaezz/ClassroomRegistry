namespace ClassroomRegistry.Domain;

public sealed class Installation
{
    private Installation() { }

    public Installation(Guid classroomId, Guid softwareId, DateOnly installedOn)
    {
        if (classroomId == Guid.Empty)
        {
            throw new ArgumentException("Укажите аудиторию.", nameof(classroomId));
        }
        if (softwareId == Guid.Empty)
        {
            throw new ArgumentException("Укажите версию программы.", nameof(softwareId));
        }

        ClassroomId = classroomId;
        SoftwareId = softwareId;
        UpdateDate(installedOn);
    }

    public Guid ClassroomId { get; private set; }
    public Guid SoftwareId { get; private set; }
    public DateOnly InstalledOn { get; private set; }
    public Classroom Classroom { get; private set; } = null!;
    public Software Software { get; private set; } = null!;

    public void UpdateDate(DateOnly installedOn)
    {
        if (installedOn == default)
        {
            throw new ArgumentException("Укажите дату регистрации.", nameof(installedOn));
        }

        InstalledOn = installedOn;
    }
}

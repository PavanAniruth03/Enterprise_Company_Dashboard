using System;

namespace EnterpriseDashboard.API.Modules.Auth.Services;

public class AuditService
{
    public void Record(string eventName, string subject, string info)
    {
        // Today: console/file sink. Later: DB audit table per SRS.
        Console.WriteLine($"[AUDIT] {DateTime.UtcNow:o} {eventName} {subject} {info}");
    }
}
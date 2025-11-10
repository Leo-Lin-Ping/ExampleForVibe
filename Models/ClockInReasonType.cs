namespace MyDashboardApp.Models
{
    public enum ClockInReasonType
    {
        OnTime = 0,     // 準時
        Late = 1,       // 遲到
        EarlyLeave = 2, // 早退
        Sick = 3,       // 病假
        Personal = 4    // 事假
    }
}
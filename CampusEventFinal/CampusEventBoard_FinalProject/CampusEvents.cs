using System;
using System.Collections.Generic;
using System.Text;


namespace CampusEventBoard_FinalProject;

public class CampusEvents
{
    public string EventTitle { get; set; } = "";
    public string EventHost { get; set; } = "";
    public string EventDescription { get; set; } = "";
    public string EventLocation { get; set; } = "";
    public DateTime EventDate { get; set; } = DateTime.MinValue;
    public bool IsRSVPed { get; set; } = false;
    public bool IsUserCreated { get; set; } = false;
}
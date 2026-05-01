using System;
using System.Collections.Generic;

public class PlayerDto : IData
{
    public string id { get; set; }
    public string name { get; set; }

    public PlayerDto(string id, string name)
    {
        this.id = id;
        this.name = name;
    }
}

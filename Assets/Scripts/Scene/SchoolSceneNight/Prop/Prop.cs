using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Prop
{
    // 固定的道具名称和描述（只读属性）
    public string Name { get; }
    public string Description { get; }

    // 构造函数，用于初始化固定值
    public Prop(string name, string description)
    {
        Name = name;
        Description = description;
    }
}
